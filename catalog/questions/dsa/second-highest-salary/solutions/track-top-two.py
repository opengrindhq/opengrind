def second_highest_salary(names: list[str], salaries: list[int]) -> str:
    best, best_name = -1, ""
    second, second_name = -1, ""
    for name, salary in zip(names, salaries):
        if salary > best:
            second, second_name = best, best_name
            best, best_name = salary, name
        elif salary < best and salary > second:
            second, second_name = salary, name
    return second_name if second >= 0 else ""
