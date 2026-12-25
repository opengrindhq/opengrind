def check_leap_years(years: list[int]) -> list[str]:
    # Wrong on purpose: every multiple of 4 is called a leap year, century years included.
    return ["Yes" if y % 4 == 0 else "No" for y in years]
