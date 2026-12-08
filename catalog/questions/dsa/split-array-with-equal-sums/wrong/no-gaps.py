def split_array_with_equal_sums(nums: list[int]) -> bool:
    # Wrong on purpose: cut the whole list into four contiguous pieces, never skipping an element.
    n = len(nums)
    prefix = [0] * (n + 1)
    for index, value in enumerate(nums):
        prefix[index + 1] = prefix[index] + value
    total = prefix[n]
    if total % 4 != 0:
        return False
    target = total // 4
    for a in range(1, n):
        if prefix[a] != target:
            continue
        for b in range(a + 1, n):
            if prefix[b] != 2 * target:
                continue
            for c in range(b + 1, n):
                if prefix[c] == 3 * target:
                    return True
    return False
