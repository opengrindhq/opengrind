def count_pairs_with_weighted_sum(values, x, y, total):
    n = len(values)
    count = 0
    for i in range(n):
        for j in range(i + 1, n):
            earlier = values[i]
            later = values[j]
            pair_sum = earlier * x + later * y
            if pair_sum == total:
                count += 1
    return count
