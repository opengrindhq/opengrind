def check_leap_years(years: list[int]) -> list[str]:
    # Wrong on purpose: every multiple of 4 is treated as a leap year, centuries included.
    return ["Yes" if y % 4 == 0 else "No" for y in years]
