def count_registrations(districts: int, letters: int, digits: list[int]) -> int:
    # Wrong on purpose: every district is assumed to get a code of its own, even when there are more districts than codes.
    k = len(digits)
    return districts * letters * letters * k ** 4
