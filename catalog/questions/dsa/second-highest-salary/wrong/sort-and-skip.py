def second_highest_salary(names: list[str], salaries: list[int]) -> str:
    # Wrong on purpose: sort by salary, highest first, and take the second employee, who may share the top salary.
    ranked = sorted(zip(salaries, names), reverse=True)
    if len(ranked) < 2:
        return ""
    return ranked[1][1]
