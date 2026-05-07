using System;
using Domain.Models;
using Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Properties.Controllers;
[ApiController]
[Route("api/member")]
public class MemberController
{
    private MemberService _member = new();
    [HttpGet]
    public async Task<List<Member>> GetAll()
    {
        return await _member.GetAllMembers();
    }
    [HttpPost]
    public async Task AddMember(Member member)
    {
        await _member.AddMember(member);
    }
    [HttpGet("{id:int}")]
    public async Task<Member?> GetById(int id)
    {
        return await _member.GetMemberById(id);
    }
    [HttpDelete("{id:int}")]
    public async Task DeleteMember(int id)
    {
        await _member.DeleteMember(id);
    }
    [HttpPatch]
    public async Task Update(Member member)
    {
        await _member.Update(member);
    }
    [HttpGet("api/popular")]
    public async Task<dynamic> GetPopular()
    {
        return await _member.GetPopularMember();
    }
    [HttpGet("api/total")]
    public async Task<int> GetInt()
    {
        return await _member.TotalBorrowings();
    }

}
