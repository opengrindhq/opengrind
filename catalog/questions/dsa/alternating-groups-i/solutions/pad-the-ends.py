def number_of_alternating_groups(colors: list[int]) -> int:
    n = len(colors)
    padded = [colors[n - 1]] + colors + [colors[0]]
    count = 0
    for p in range(1, n + 1):
        left = padded[p - 1]
        middle = padded[p]
        right = padded[p + 1]
        if middle != left and middle != right:
            count += 1
    return count
