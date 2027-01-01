def bit_operations(n: int, i: int) -> list[int]:
    digits = []  # binary digits of n, lowest position first, long enough to reach bit i
    rest = n
    while rest > 0 or len(digits) <= i:
        digits.append(rest % 2)
        rest //= 2

    def rebuild(new_digit: int) -> int:
        total = 0
        for position in range(len(digits) - 1, -1, -1):
            digit = new_digit if position == i else digits[position]
            total = total * 2 + digit
        return total

    return [digits[i], rebuild(1), rebuild(0), rebuild(1 - digits[i]), sum(digits)]
