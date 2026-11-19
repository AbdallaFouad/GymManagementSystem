using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Helpers
{

    public sealed record Result(bool Success , string? Error = null , ResultKind Kind = ResultKind.Ok) 
    {
        public static Result Ok()
        {
            return new Result(true);
        }

        public static Result Fail(string Error , ResultKind resultKind = ResultKind.Conflict)
        {
            return new Result(false, Error, resultKind);
        }

        public static Result NotFound(string Error = "Not Found")
        {
            return new Result(false, Error, ResultKind.NotFound);
        }

        public static Result Validation(string Error = "Validation Failed")
        {
            return new Result(false, Error, ResultKind.ValidationFailed);
        }
    }
    public sealed record Result<T>(bool Success, T? Value, string? Error = null, ResultKind Kind = ResultKind.Ok)
    {
        public static Result<T> Ok(T value)
        {
            return new Result<T>(true,value);
        }

        public static Result<T> Fail(string Error, ResultKind resultKind = ResultKind.Conflict)
        {
            return new Result<T>(false,default, Error, resultKind);
        }

        public static Result<T> NotFound(string Error = "Not Found")
        {
            return new Result<T>(false, default ,Error, ResultKind.NotFound);
        }

        public static Result<T> Validation(string Error = "Validation Failed")
        {
            return new Result<T>(false,default, Error, ResultKind.ValidationFailed);
        }
    }
    public enum ResultKind
    {
        Ok,
        NotFound,
        Conflict,
        ValidationFailed,
        Forbidden,

    }
}
