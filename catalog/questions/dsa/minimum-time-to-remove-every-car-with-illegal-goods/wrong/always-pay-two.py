def minimum_time(s: str) -> int:
    # Wrong on purpose: a side is never cleared whole, so every illegal car always costs 2.
    n = len(s)
    from_left = [0] * (n + 1)
    for i in range(1, n + 1):
        from_left[i] = from_left[i - 1] + (2 if s[i - 1] == "1" else 0)
    from_right = [0] * (n + 1)
    for j in range(1, n + 1):
        from_right[j] = from_right[j - 1] + (2 if s[n - j] == "1" else 0)
    return min(from_left[i] + from_right[n - i] for i in range(n + 1))
