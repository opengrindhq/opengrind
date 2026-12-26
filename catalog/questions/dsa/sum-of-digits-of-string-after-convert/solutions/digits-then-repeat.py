def get_lucky(s: str, k: int) -> int:
    digits = ""
    for letter in s:
        value = ord(letter) - ord("a") + 1
        digits += str(value)
    # Round 1 reads the digits from text, because the number can have 200 of them.
    total = 0
    for digit in digits:
        total += int(digit)
    # From here on, the total is small enough to be an ordinary integer.
    for _ in range(k - 1):
        next_total = 0
        rest = total
        while rest > 0:
            next_total += rest % 10
            rest //= 10
        total = next_total
    return total
