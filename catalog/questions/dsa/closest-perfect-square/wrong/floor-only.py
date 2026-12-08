def closest_squares(numbers: list[int]) -> list[list[int]]:
    # Wrong on purpose: always reports the square just below N.
    result = []
    for n in numbers:
        low = int(n ** 0.5)
        while low * low > n:
            low -= 1
        while (low + 1) * (low + 1) <= n:
            low += 1
        result.append([low * low, n - low * low])
    return result
