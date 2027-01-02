def max_or_sum(arr1: list[int], arr2: list[int]) -> int:
    n = len(arr1)
    # For each length, the largest OR of a run that long, and the two added.
    best1 = [0] * (n + 1)
    best2 = [0] * (n + 1)
    score = [0] * (n + 1)
    for start in range(n):
        or1 = or2 = 0
        for end in range(start, n):
            or1 |= arr1[end]  # the OR of arr1 from start to end
            or2 |= arr2[end]
            length = end - start + 1
            best1[length] = max(best1[length], or1)
            best2[length] = max(best2[length], or2)
            score[length] = best1[length] + best2[length]
    return max(score)
