def number_of_alternating_groups(colors, k):
    n = len(colors)
    count = 0
    for start in range(n):
        if all(colors[(start + t) % n] != colors[(start + t + 1) % n] for t in range(k - 1)):
            count += 1
    return count
