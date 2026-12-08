def get_lucky(s: str, k: int) -> int:
    # Wrong on purpose: adds up the digits once and ignores the remaining passes.
    digits = "".join(str(ord(c) - ord("a") + 1) for c in s)
    return sum(int(d) for d in digits)
