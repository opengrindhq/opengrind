def count_pairs_with_weighted_sum(values, x, y, total):
    n = len(values)
    count = 0
    for i in range(n):
        for j in range(i + 1, n):
            if values[i] * x + values[j] * y == total:
                count += 1
    return count
