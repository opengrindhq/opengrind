def minimum_cost(s: str) -> int:
    n = len(s)
    total = 0
    for i in range(n - 1):
        if s[i] != s[i + 1]:
            # Flipping 0..i costs i + 1; flipping i+1..n-1 costs n - i - 1. Either one fixes this place alone.
            total += min(i + 1, n - i - 1)
    return total
