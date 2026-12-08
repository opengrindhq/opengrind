def count_complete_subarrays(nums: list[int]) -> int:
    # Wrong on purpose: from each start it counts only the shortest complete stretch, not the longer ones that also work.
    need = len(set(nums))
    total = 0
    for start in range(len(nums)):
        seen = set()
        for end in range(start, len(nums)):
            seen.add(nums[end])
            if len(seen) == need:
                total += 1
                break
    return total
