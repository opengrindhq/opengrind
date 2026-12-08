def count_distinct_digit_numbers(n: int) -> int:
    # Wrong on purpose: counts the distinct-digit numbers below n and leaves out n itself.
    digits = str(n)
    length = len(digits)

    def arrangements(available: int, places: int) -> int:
        ways = 1
        for step in range(places):
            if available - step <= 0:
                return 0
            ways *= available - step
        return ways

    total = 0
    for size in range(1, length):
        total += 9 * arrangements(9, size - 1)
    used = set()
    for pos, ch in enumerate(digits):
        current = int(ch)
        low = 1 if pos == 0 else 0
        for digit in range(low, current):
            if digit not in used:
                total += arrangements(10 - len(used) - 1, length - pos - 1)
        if current in used:
            return total
        used.add(current)
    return total
