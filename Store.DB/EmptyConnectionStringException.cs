using System;

namespace Store.DB;

public class EmptyConnectionStringException()
    : Exception("Строка подключения к БД пустая")
{ }
