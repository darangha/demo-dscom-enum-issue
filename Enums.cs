using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace TestEnum
{
    [ComVisible(true)]
    [Guid("95406948-768C-4C6F-8273-C6B4FCF64343")]
    public enum TestCOMEnum
    {
        dummy1,
        dummy2,
    }
    [ComVisible(true)]
    [Guid("B38F0B4E-3795-4C0A-B6F4-8E26B44D0372")]
    public enum TestCOMEnumLong : long
    {
        dummy1,
        dummy2,
    }
    [ComVisible(true)]
    [Guid("1B90052B-CEF4-4C69-9DEA-E28209B8ED6D")]
    public enum TestCOMEnumInt : int
    {
        dummy1,
        dummy2,
    }
    [ComVisible(true)]
    [Guid("0BFB2921-9F31-4FCB-89F5-A09F126D4F4E")]
    public enum TestCOMEnumShort : short
    {
        dummy1,
        dummy2,
    }
    [ComVisible(true)]
    [Guid("3929FF99-6E62-4A60-AB87-7A97568D3353")]
    public enum TestCOMEnumInt16 : Int16
    {
        dummy1,
        dummy2,
    }
    [ComVisible(true)]
    [Guid("0C4B9EB2-BAB9-49F7-B46E-FCB7ED495C18")]
    public enum TestCOMEnumInt32 : Int32
    {
        dummy1,
        dummy2,
    }
    [ComVisible(true)]
    [Guid("179F9C03-CB0C-4F57-90B6-71F2AA4A1460")]
    public enum TestCOMEnumInt64 : Int64
    {
        dummy1,
        dummy2,
    }
}
