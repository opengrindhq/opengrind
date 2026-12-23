def subsets_with_dup(nums):
    seen = set()
    for mask in range(1 << len(nums)):
        # One bit for each position: 1 takes the value there, 0 leaves it.
        bits = [(mask >> i) & 1 for i in range(len(nums))]
        # Sorted, so the same values picked from other positions give the same subset.
        subset = tuple(sorted(nums[i] for i in range(len(nums)) if bits[i]))
        seen.add(subset)
    return [list(each) for each in seen]
