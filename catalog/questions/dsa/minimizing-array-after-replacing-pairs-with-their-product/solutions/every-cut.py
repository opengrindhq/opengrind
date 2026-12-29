def min_array_length(nums: list[int], k: int) -> int:
    n = len(nums)
    best = list(range(n + 1))  # best[i]: the shortest length the first i numbers can reach
    start = 0  # where the last group of this best plan begins
    for i in range(1, n + 1):
        product = 1
        for j in range(i - 1, -1, -1):
            # Past k the exact product doesn't matter, so cap it. A zero still turns it into 0.
            product = min(product * nums[j], k + 1)
            fits = product <= k or j == i - 1  # a number alone needs no move
            if fits and best[j] + 1 <= best[i]:
                best[i] = best[j] + 1
                start = j
    return best[n]
