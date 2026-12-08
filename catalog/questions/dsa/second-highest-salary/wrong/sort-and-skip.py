def second_highest_salary(names: list[str], salaries: list[int]) -> str:
    # Wrong on purpose: sort from highest salary down and take the second row, which fails when the top salary is shared.
    ranked = sorted(zip(salaries, names), reverse=True)
    if len(ranked) < 2:
        return ""
    return ranked[1][1]
