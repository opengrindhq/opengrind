def find_max_min_duplicates(nums: list[int]) -> list[list[int]]:
    counts = {}
    greatest = smallest = nums[0]
    for value in nums:
        counts[value] = counts.get(value, 0) + 1
        greatest = max(greatest, value)
        smallest = min(smallest, value)
    duplicates = sorted(value for value, count in counts.items() if count > 1)
    return [[greatest, smallest], duplicates]
