def median_of_uniqueness_array(nums: list[int]) -> int:
    n = len(nums)
    counts = []
    for start in range(n):
        seen = set()
        for end in range(start, n):
            seen.add(nums[end])
            counts.append(len(seen))
    ordered = sorted(counts)
    # The median's place in the sorted list, counted from 1: the smaller of two middle entries.
    place = (len(ordered) - 1) // 2 + 1
    return ordered[place - 1]
