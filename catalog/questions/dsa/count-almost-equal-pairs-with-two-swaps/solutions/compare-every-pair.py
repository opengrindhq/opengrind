def reach(x, width):
    digits = str(x).zfill(width)
    values = {x}
    for a in range(len(digits)):
        for b in range(a + 1, len(digits)):
            swapped = digits[:a] + digits[b] + digits[a + 1:b] + digits[a] + digits[b + 1:]
            values.add(int(swapped))
    return values


def count_almost_equal_pairs(nums):
    width = len(str(max(nums)))
    reachable = []
    for x in nums:
        values = reach(x, width)
        reachable.append(values)
    count = 0
    for i in range(len(nums) - 1):
        for j in range(i + 1, len(nums)):
            shared = reachable[i] & reachable[j]
            if shared:
                count += 1
    return count
