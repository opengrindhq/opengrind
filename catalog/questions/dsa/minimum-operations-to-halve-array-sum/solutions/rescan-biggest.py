def halve_array(nums: list[int]) -> int:
    values = list(nums)
    total = sum(nums)
    goal = total / 2
    removed = 0
    ops = 0
    while removed < goal:
        i = max(range(len(values)), key=values.__getitem__)  # the biggest number now, the first one on a tie
        biggest = values[i]
        half = biggest / 2  # one half leaves the sum, the other stays
        values[i] = half
        removed += half
        ops += 1
    return ops
