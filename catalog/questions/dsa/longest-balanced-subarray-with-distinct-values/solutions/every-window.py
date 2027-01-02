def longest_balanced(nums: list[list[int]]) -> int:
    best = 0
    for start in range(len(nums)):
        counts = [0, 0, 0]
        seen = set()
        longest = 0
        stop = start
        while stop < len(nums) and nums[stop][1] not in seen:
            cat, val = nums[stop]
            seen.add(val)
            counts[cat] += 1
            stop += 1
            if counts[0] == counts[1] == counts[2]:
                longest = stop - start
        best = max(best, longest)
    return best
