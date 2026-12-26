def second_highest_salary(names: list[str], salaries: list[int]) -> str:
    top, top_name = -1, ""
    second, second_name = -1, ""
    for name, salary in zip(names, salaries):
        if salary > top:
            second, second_name = top, top_name
            top, top_name = salary, name
        elif salary < top and salary > second:
            second, second_name = salary, name
    return second_name if second >= 0 else ""
