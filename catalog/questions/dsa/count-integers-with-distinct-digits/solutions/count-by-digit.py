def count_distinct_digit_numbers(n: int) -> int:
    digits = str(n)
    length = len(digits)

    def arrangements(unused: int, places: int) -> int:
        ways = 1
        for step in range(places):
            if unused - step <= 0:
                return 0
            ways *= unused - step
        return ways

    shorter = 0
    for size in range(1, length):
        group = 9 * arrangements(9, size - 1)
        shorter += group
    total = shorter
    used = set()
    for pos in range(length):
        current = int(digits[pos])
        low = 1 if pos == 0 else 0
        smaller = [digit for digit in range(low, current) if digit not in used]
        choices = len(smaller)
        places = length - pos - 1
        ways = arrangements(9 - pos, places)
        block = choices * ways
        total += block
        if current in used:
            return total
        used.add(current)
    return total + 1
