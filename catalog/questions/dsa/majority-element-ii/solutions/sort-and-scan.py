def majority_element(nums: list[int]) -> list[int]:
    n = len(nums)
    ordered = sorted(nums)
    result = []
    start = 0
    while start < n:
        value = ordered[start]
        end = start
        while end < n and ordered[end] == value:
            end += 1
        count = end - start  # the length of this run
        tripled = 3 * count
        if tripled > n:
            result.append(value)
        start = end
    return result
