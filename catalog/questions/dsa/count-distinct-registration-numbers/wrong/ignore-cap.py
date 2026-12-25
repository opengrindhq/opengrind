def count_registrations(districts: int, letters: int, digits: list[int]) -> int:
    k = len(digits)
    series = letters * letters
    numbers = 1
    for place in range(4):
        numbers *= k
    share = series * numbers
    # Wrong on purpose: every district is assumed to get a code of its own, even when there are more districts than codes.
    codes = districts
    total = codes * share
    return total
