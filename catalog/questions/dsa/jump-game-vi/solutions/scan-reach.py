def max_result(nums: list[int], k: int) -> int:
    best = [nums[0]]  # best[i]: the largest score of a walk that lands on i
    for i in range(1, len(nums)):
        start = max(0, i - k)  # the furthest position that can jump to i
        source = start  # the position to jump from: the best score in reach
        for j in range(start, i):
            if best[j] > best[source]:
                source = j
        best.append(nums[i] + best[source])
    return best[-1]
