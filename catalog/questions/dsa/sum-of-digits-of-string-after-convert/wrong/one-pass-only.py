def get_lucky(s: str, k: int) -> int:
    # Wrong on purpose: does round 1 and ignores the rounds after it.
    digits = "".join(str(ord(letter) - ord("a") + 1) for letter in s)
    return sum(int(digit) for digit in digits)
