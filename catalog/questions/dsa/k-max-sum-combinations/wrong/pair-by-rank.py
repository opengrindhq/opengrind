def k_max_sum_combinations(a: list[int], b: list[int], k: int) -> list[int]:
    # Wrong on purpose: pairs the i-th largest of a with the i-th largest of b only.
    x = sorted(a, reverse=True)
    y = sorted(b, reverse=True)
    sums = []
    for i in range(len(a)):
        total = x[i] + y[i]
        sums.append(total)
    sums.sort(reverse=True)
    return sums[:k]
