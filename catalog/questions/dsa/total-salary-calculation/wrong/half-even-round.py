def total_salary(basic: int, grade: str) -> int:
    # Wrong on purpose: a tie goes to the even number, as Python's round() does.
    allowance = 1700 if grade == 'A' else 1500 if grade == 'B' else 1300
    hundredths = 159 * basic + 100 * allowance
    total, left_over = divmod(hundredths, 100)
    if left_over > 50 or (left_over == 50 and total % 2 == 1):
        total += 1
    return total
