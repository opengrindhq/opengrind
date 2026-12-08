def check_leap_years(years: list[int]) -> list[str]:
    # Wrong on purpose: forgets the 400 exception, so 2000 comes out as not a leap year.
    return ["Yes" if y % 4 == 0 and y % 100 != 0 else "No" for y in years]
