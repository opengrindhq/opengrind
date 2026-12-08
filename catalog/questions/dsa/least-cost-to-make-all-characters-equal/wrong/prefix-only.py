def minimum_cost(s: str) -> int:
    # Wrong on purpose: every change is fixed by flipping the prefix, never the suffix.
    total = 0
    for i in range(len(s) - 1):
        if s[i] != s[i + 1]:
            total += i + 1
    return total
