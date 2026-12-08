def count_registrations(districts: int, letters: int, digits: list[int]) -> int:
    k = len(digits)
    codes = min(districts, k * k)
    return codes * letters * letters * k ** 4
