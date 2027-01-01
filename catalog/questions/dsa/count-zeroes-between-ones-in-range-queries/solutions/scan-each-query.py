def count_zeros_between_ones(nums: list[int], queries: list[list[int]]) -> list[int]:
    result = []
    for l, r in queries:
        seen_one = False
        waiting = 0
        count = 0
        for i in range(l, r + 1):
            added = 0
            if nums[i] == 1:
                # Every waiting zero now has a 1 on both sides.
                added = waiting
                count += added
                waiting = 0
                seen_one = True
            elif seen_one:
                waiting += 1
        result.append(count)
    return result
