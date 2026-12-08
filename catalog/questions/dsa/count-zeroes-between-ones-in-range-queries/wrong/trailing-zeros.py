def count_zeros_between_ones(nums: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: counts every zero from the first 1 to the end of the range, including trailing zeroes.
    result = []
    for l, r in queries:
        first = next((i for i in range(l, r + 1) if nums[i] == 1), None)
        if first is None:
            result.append(0)
            continue
        result.append(sum(1 for i in range(first, r + 1) if nums[i] == 0))
    return result
