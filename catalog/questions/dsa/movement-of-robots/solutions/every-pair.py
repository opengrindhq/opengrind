def sum_distance(nums, s, d):
    final = [x + d if c == "R" else x - d for x, c in zip(nums, s)]
    total = 0
    for i in range(len(final)):
        for j in range(i + 1, len(final)):
            total += abs(final[i] - final[j])
    return total % (10**9 + 7)
