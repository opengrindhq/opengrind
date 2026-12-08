def majority_element(nums: list[int]) -> list[int]:
    ordered = sorted(nums)
    result = []
    start = 0
    while start < len(ordered):
        end = start
        while end < len(ordered) and ordered[end] == ordered[start]:
            end += 1
        if 3 * (end - start) > len(nums):
            result.append(ordered[start])
        start = end
    return result
