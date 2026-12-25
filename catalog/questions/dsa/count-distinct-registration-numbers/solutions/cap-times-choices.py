def count_registrations(districts: int, letters: int, digits: list[int]) -> int:
    k = len(digits)
    # What one district can issue, whatever its code is.
    series = letters * letters
    numbers = 1
    for place in range(4):
        numbers *= k
    share = series * numbers
    # Only k * k two-digit codes exist, and no two districts share one.
    pool = k * k
    codes = min(districts, pool)
    total = codes * share
    return total
