def total_salary(basic: int, grade: str) -> int:
    # Wrong on purpose: exact halves go to the even neighbour, as Python's round() does.
    allowance = 1700 if grade == 'A' else 1500 if grade == 'B' else 1300
    q, r = divmod(159 * basic + 100 * allowance, 100)
    if r > 50 or (r == 50 and q % 2 == 1):
        q += 1
    return q
