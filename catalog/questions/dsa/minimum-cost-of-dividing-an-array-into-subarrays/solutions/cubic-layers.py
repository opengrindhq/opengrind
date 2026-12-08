def minimum_cost(nums: list[int], cost: list[int], k: int) -> int:
    # The obvious version: try every earlier cut for every piece count. Correct, but about n cubed steps.
    n = len(nums)
    prefix = [0] * (n + 1)
    total = [0] * (n + 1)
    for j in range(n):
        prefix[j + 1] = prefix[j] + nums[j]
        total[j + 1] = total[j] + cost[j]
    best = [0] + [None] * n
    answer = None
    for pieces in range(1, n + 1):
        new = [None] * (n + 1)
        for b in range(pieces, n + 1):
            x = prefix[b] + k * pieces
            for a in range(pieces - 1, b):
                if best[a] is not None:
                    value = best[a] + x * (total[b] - total[a])
                    if new[b] is None or value < new[b]:
                        new[b] = value
        best = new
        if best[n] is not None and (answer is None or best[n] < answer):
            answer = best[n]
    return answer
