using AutoMapper;
using AutoMapper.Execution;
using MVC02.Entities;
using MVC02.RepositoriesContracts;
using MVC02.Services.Contracts;
using MVC02.ViewModels.MemberViewModels;
using Member = MVC02.Entities.Member;

namespace MVC02.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachmentService _attachmentService;
        private const string PhotosFolder = "MembersPhoto";
        public MemberService(IMemberRepository memberRepository, IMapper mapper,IMembershipRepository membershipRepository , IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
            _attachmentService = attachmentService;
        }


        public  async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<MemberViewModel>>(members);

            //return members.Select(m => new MemberViewModel
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.Phone,
            //    Gender = m.Gender.ToString()

            //});

        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(int id, CancellationToken ct = default)
        {
            var memberDetails = await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMembershipAsync(id, ct);

            if (memberDetails == null)
                return null;

            //var memberDetailsViewModel = new MemberDetailsViewModel
            //{
            //    Id = memberDetails.Id,
            //    Name = memberDetails.Name,
            //    Email = memberDetails.Email,
            //    Phone = memberDetails.Phone,
            //    Gender = memberDetails.Gender.ToString(),
            //    DateOfBirth = memberDetails.DateOfBirth.ToShortDateString(),
            //    Address = $"{memberDetails.Address.BuildingNumber}-{memberDetails.Address.City}-{memberDetails.Address.Street}",
            //    PlanName = memberDetails.MemberSubscriptions.FirstOrDefault()?.Plan?.Name,
            //    MembershipStartDate = memberDetails.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
            //    MembershipEndDate = memberDetails.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
            //    MembershipStatus = memberDetails.MemberSubscriptions.FirstOrDefault()?.Status,
            //};
            
                return _mapper.Map<MemberDetailsViewModel>(memberDetails);
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth<= DateOnly.FromDateTime(DateTime.Now.AddYears(-16));

            if (!isOldEnough)
                return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
                return false;

            await using var photoInputStream = model.PhotoFile.OpenReadStream();

            var photo = await _attachmentService.UploadAsync(photoInputStream, model.PhotoFile.FileName, PhotosFolder, ct);

            if (string.IsNullOrEmpty(photo))
                return false;

            var member =_mapper.Map<CreateMemberViewModel,Member>(model);
            member.Photo = photo;

            var result =await _memberRepository.AddAsync(member, ct);
            return result > 0;

        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct=default)
        {
           var member = await _memberRepository.FirstOrDefault(m => m.Id == id);

            return member is null? null : _mapper.Map<Member, UpdateMemberViewModel>(member);

           
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member =await _memberRepository.FirstOrDefault(m => m.Id == id, tracking: true,ct);

            if (member is null)
                return false;
            if(await _memberRepository.AnyAsync(m=>m.Email==model.Email && m.Id!=id, ct))
                return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct))
                return false;

            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.UtcNow;

           return await _memberRepository.UpdateAsync(ct)>0;

        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefault(m => m.Id == id, tracking: true, ct);

            if (member is null)
                return false;
            if (await _membershipRepository.AnyAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, ct))
                return false;


            var result = await _memberRepository.DeleteAsync(member, ct);
            return result > 0;

        }
    }
}
