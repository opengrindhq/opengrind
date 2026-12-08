def longest_balanced(nums: list[list[int]]) -> int:
    best = 0
    for start in range(len(nums)):
        counts = [0, 0, 0]
        seen = set()
        for end in range(start, len(nums)):
            cat, val = nums[end]
            if val in seen:
                break
            seen.add(val)
            counts[cat] += 1
            if counts[0] == counts[1] == counts[2]:
                best = max(best, end - start + 1)
    return best
