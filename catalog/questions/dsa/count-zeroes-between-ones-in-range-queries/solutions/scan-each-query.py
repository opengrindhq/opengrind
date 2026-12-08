def count_zeros_between_ones(nums: list[int], queries: list[list[int]]) -> list[int]:
    result = []
    for l, r in queries:
        seen_one = False
        pending = 0
        count = 0
        for i in range(l, r + 1):
            if nums[i] == 1:
                count += pending
                pending = 0
                seen_one = True
            elif seen_one:
                pending += 1
        result.append(count)
    return result
