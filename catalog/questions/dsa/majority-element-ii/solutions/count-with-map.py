def majority_element(nums: list[int]) -> list[int]:
    n = len(nums)
    counts = {}
    for value in nums:
        count = counts.get(value, 0) + 1
        counts[value] = count
    result = []
    for value, count in counts.items():
        tripled = 3 * count
        if tripled > n:
            result.append(value)
    return result
