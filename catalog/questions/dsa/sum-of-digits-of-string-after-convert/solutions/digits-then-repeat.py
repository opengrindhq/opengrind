def get_lucky(s: str, k: int) -> int:
    digits = "".join(str(ord(c) - ord("a") + 1) for c in s)
    total = sum(int(d) for d in digits)
    for _ in range(k - 1):
        total = sum(int(d) for d in str(total))
    return total
