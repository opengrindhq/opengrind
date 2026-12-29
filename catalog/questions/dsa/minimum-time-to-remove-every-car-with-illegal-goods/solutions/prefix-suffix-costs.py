def minimum_time(s: str) -> int:
    n = len(s)
    # from_left[i]: least time for the first i cars. Car i leaves by the left end, and then so does
    # every car before it, or it doesn't, and then it costs 2 with illegal goods and 0 without.
    from_left = [0] * (n + 1)
    for i in range(1, n + 1):
        pay_left = 2 if s[i - 1] == "1" else 0
        take_left = i
        add_left = from_left[i - 1] + pay_left
        from_left[i] = min(take_left, add_left)
    # from_right[j]: the same for the last j cars, which can leave by the right end.
    from_right = [0] * (n + 1)
    for j in range(1, n + 1):
        pay_right = 2 if s[n - j] == "1" else 0
        take_right = j
        add_right = from_right[j - 1] + pay_right
        from_right[j] = min(take_right, add_right)
    # Cut the train after `cut` cars and add the two parts.
    best = from_right[n]
    for cut in range(n + 1):
        left = from_left[cut]
        right = from_right[n - cut]
        total = left + right
        best = min(best, total)
    return best
