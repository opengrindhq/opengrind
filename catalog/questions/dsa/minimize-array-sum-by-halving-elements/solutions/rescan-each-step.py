def min_sum_after_halving(nums: list[int], k: int) -> int:
    values = list(nums)
    for op in range(k):
        i = max(range(len(values)), key=values.__getitem__)  # the largest element now, the first one on a tie
        largest = values[i]
        half = largest // 2
        saved = largest - half  # what this halving takes off the sum
        if saved == 0:
            break  # every element is 0
        values[i] = half
    return sum(values)
