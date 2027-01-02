def find_max_min_duplicates(nums: list[int]) -> list[list[int]]:
    counts = {}
    greatest = smallest = nums[0]
    for value in nums:
        copies = counts.get(value, 0) + 1
        counts[value] = copies
        greatest = max(greatest, value)
        smallest = min(smallest, value)
    duplicates = []
    for value, count in counts.items():
        if count > 1:
            duplicates.append(value)
    duplicates.sort()
    return [[greatest, smallest], duplicates]
