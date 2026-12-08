def check_leap_years(years: list[int]) -> list[str]:
    return ["Yes" if y % 400 == 0 or (y % 4 == 0 and y % 100 != 0) else "No" for y in years]
