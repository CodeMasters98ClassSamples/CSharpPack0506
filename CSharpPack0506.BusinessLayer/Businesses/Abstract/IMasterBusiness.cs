using CSharpPack0506.BusinessLayer.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpPack0506.BusinessLayer.Businesses.Abstract;

public interface IMasterBusiness
{
    //Master , Fina
    bool SignContract(RegisterDto dto);
    bool AssignTerm(RegisterDto dto);
}
