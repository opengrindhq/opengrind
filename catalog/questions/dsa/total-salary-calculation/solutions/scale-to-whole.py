def total_salary(basic: int, grade: str) -> int:
    if grade == 'A':
        allowance = 1700
    elif grade == 'B':
        allowance = 1500
    else:
        allowance = 1300
    # In hundredths: 1 + 0.20 + 0.50 - 0.11 is 1.59 of the basic salary.
    hundredths = 159 * basic + 100 * allowance
    return (hundredths + 50) // 100
