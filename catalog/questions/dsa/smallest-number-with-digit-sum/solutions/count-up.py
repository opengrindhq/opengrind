def smallest_number_with_digit_sum(n: int, k: int) -> str:
    digits = [1] + [0] * (n - 1)
    while True:
        number = "".join(map(str, digits))
        total = sum(digits)
        if total == k:
            return number
        # Add one: 9s at the end turn to 0, and the digit before them goes up.
        i = n - 1
        while i >= 0 and digits[i] == 9:
            digits[i] = 0
            i -= 1
        if i < 0:
            return "-1"
        digits[i] += 1
