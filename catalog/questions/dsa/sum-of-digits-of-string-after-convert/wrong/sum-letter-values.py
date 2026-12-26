def get_lucky(s: str, k: int) -> int:
    # Wrong on purpose: adds each letter's position whole in round 1, not its digits.
    total = 0
    for letter in s:
        value = ord(letter) - ord("a") + 1
        total += value
    for _ in range(k - 1):
        total = sum(int(digit) for digit in str(total))
    return total
