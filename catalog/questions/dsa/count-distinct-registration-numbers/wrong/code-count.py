def count_registrations(districts: int, letters: int, digits: list[int]) -> int:
    k = len(digits)
    series = letters * letters
    numbers = 1
    for place in range(4):
        numbers *= k
    share = series * numbers
    # Wrong on purpose: the number of digits is used as the number of two-digit codes.
    codes = min(districts, k)
    total = codes * share
    return total
