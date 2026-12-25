def array_pair_sum(nums: list[int]) -> int:
    remaining = list(nums)
    total = 0
    while remaining:
        first = 0
        for i in range(1, len(remaining)):
            if remaining[i] < remaining[first]:
                first = i
        smallest = remaining.pop(first)
        second = 0
        for i in range(1, len(remaining)):
            if remaining[i] < remaining[second]:
                second = i
        partner = remaining.pop(second)  # lost: only smallest counts
        total += smallest
    return total
