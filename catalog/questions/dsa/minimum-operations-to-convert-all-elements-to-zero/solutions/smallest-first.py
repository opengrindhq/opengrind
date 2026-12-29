def min_operations(nums: list[int]) -> int:
    row = nums[:]
    ops = 0
    stretches = [(0, len(row) - 1)]
    for first, last in stretches:  # the list grows as stretches are split
        low = min(row[first:last + 1])
        if low > 0:
            ops += 1
        begin = first
        for i in range(first, last + 1):
            if row[i] == low:
                row[i] = 0
                if begin < i:
                    stretches.append((begin, i - 1))
                begin = i + 1
        if begin <= last:
            stretches.append((begin, last))
    return ops
