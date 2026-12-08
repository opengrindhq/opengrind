def max_frequency(nums: list[int], k: int) -> int:
    values = sorted(nums)
    best = 0
    for i in range(len(values)):
        cost = 0
        for j in range(i, -1, -1):
            # Adding values[j] to the run raises the cost by how far it is below the target.
            cost += values[i] - values[j]
            if cost > k:
                break
            best = max(best, i - j + 1)
    return best
