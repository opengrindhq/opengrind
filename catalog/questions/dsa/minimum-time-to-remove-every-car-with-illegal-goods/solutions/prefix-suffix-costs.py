def minimum_time(s: str) -> int:
    n = len(s)
    # from_left[i]: cheapest way to clear the illegal cars among the first i cars.
    # Either take all i cars from the left end, or clear the last car with one more unit from the left
    # (or 2 units from the middle when it is illegal).
    from_left = [0] * (n + 1)
    for i in range(1, n + 1):
        car = 2 if s[i - 1] == "1" else 0
        from_left[i] = min(i, from_left[i - 1] + car)
    # from_right[j]: the same for the last j cars.
    from_right = [0] * (n + 1)
    for j in range(1, n + 1):
        car = 2 if s[n - j] == "1" else 0
        from_right[j] = min(j, from_right[j - 1] + car)
    return min(from_left[i] + from_right[n - i] for i in range(n + 1))
