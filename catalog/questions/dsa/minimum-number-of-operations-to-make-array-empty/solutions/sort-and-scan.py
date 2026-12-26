def min_operations(nums: list[int]) -> int:
    ordered = sorted(nums)
    total = 0
    start = 0
    for end in range(1, len(ordered) + 1):
        if end == len(ordered) or ordered[end] != ordered[start]:
            count = end - start
            if count == 1:
                return -1
            moves = (count + 2) // 3
            total += moves
            start = end
    return total
