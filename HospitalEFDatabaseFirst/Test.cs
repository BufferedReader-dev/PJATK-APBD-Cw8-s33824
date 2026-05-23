using System.Runtime.InteropServices.JavaScript;
using HospitalEFDatabaseFirst.Services;
using Microsoft.EntityFrameworkCore;

namespace HospitalEFDatabaseFirst;

public class Test
{
    List<string> TestLst = new List<String> { "Kowalski", "Zuzanna", "Integratski" };

    public void DoTest()
    {
        
    var res = TestLst.Where(x => x.Contains("ki")).ToList();

        foreach(var el in res){
        Console.WriteLine(el);
    }



}
    public void DoTest2()
    {
        var from1 = new DateTime(2020, 10, 5);
        var from2 = new DateTime(2031, 10, 5);

        DateTime? to1 = new DateTime(2030, 10,5);
        to1 = null;
        DateTime? to2 = new DateTime(2032, 10,5);
        //to2 = null;

        var ser = new PatientsService(null);

        Console.WriteLine(ser.Overlap(from1, to1, from2, to2));
    }    

}