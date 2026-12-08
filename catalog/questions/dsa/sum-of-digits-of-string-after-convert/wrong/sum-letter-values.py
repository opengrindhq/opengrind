def get_lucky(s: str, k: int) -> int:
    # Wrong on purpose: adds the alphabet positions directly instead of their digits.
    total = sum(ord(c) - ord("a") + 1 for c in s)
    for _ in range(k - 1):
        total = sum(int(d) for d in str(total))
    return total
