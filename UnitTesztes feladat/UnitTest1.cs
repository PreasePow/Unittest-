using Xunit;
using StudentProject;
using System.Collections.Generic;

namespace StudentTests
{
    public class StudentTests
    {
        private StudentManager _manager;

        public StudentTests() => _manager = new StudentManager();

        [Fact] public void Test_Add_Success() => Assert.True(_manager.AddStudent(new Student { Id = "S1", Name = "Tomi" }));
        [Fact] public void Test_Add_Null() => Assert.False(_manager.AddStudent(null));
        [Fact] public void Test_Remove_Works() { _manager.AddStudent(new Student { Id = "S1" }); Assert.True(_manager.RemoveStudent("S1")); }
        [Fact] public void Test_Count_IsCorrect() { _manager.AddStudent(new Student { Id = "S1" }); Assert.Equal(1, _manager.GetStudentCount()); }
        [Fact] public void Test_GetById_Found() { var s = new Student { Id = "S2" }; _manager.AddStudent(s); Assert.Equal(s, _manager.GetById("S2")); }
        [Fact] public void Test_Clear_EmptyList() { _manager.AddStudent(new Student { Id = "S1" }); _manager.ClearAll(); Assert.Equal(0, _manager.GetStudentCount()); }
        [Fact] public void Test_IsEmpty_TrueAtStart() => Assert.True(_manager.IsEmpty());
        [Fact] public void Test_Search_ReturnsMatches() { _manager.AddStudent(new Student { Id = "1", Name = "Gábor" }); Assert.Equal(1, _manager.SearchByName("Gáb").Count); }
        [Fact] public void Test_Update_ChangesName() { _manager.AddStudent(new Student { Id = "1", Name = "Régi" }); _manager.UpdateName("1", "Új"); Assert.Equal("Új", _manager.GetById("1").Name); }
        [Fact] public void Test_GetAll_NotNull() => Assert.NotNull(_manager.GetAll());
        [Fact] public void Test_GetFirst_ReturnsCorrect() { var s = new Student { Id = "1" }; _manager.AddStudent(s); Assert.Equal(s, _manager.GetFirst()); }
    }
}