def incremovable_subarray_count(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for i in range(n):
        works = 0
        for j in range(i, n):
            # Remove nums[i..j], then check that every kept value is above the one before it.
            kept = nums[:i] + nums[j + 1:]
            rises = True
            for k in range(1, len(kept)):
                if kept[k - 1] >= kept[k]:
                    rises = False
                    break
            if rises:
                works += 1
        total += works
    return total
