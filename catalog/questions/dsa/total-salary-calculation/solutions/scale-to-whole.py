def total_salary(basic: int, grade: str) -> int:
    if grade == 'A':
        allowance = 1700
    elif grade == 'B':
        allowance = 1500
    else:
        allowance = 1300
    # Percent of basic: 100 + 20 + 50 - 11 = 159. One percent of a unit is one hundredth.
    hundredths = 159 * basic + 100 * allowance
    # A leftover of 50 or more carries one more whole unit.
    return (hundredths + 50) // 100
