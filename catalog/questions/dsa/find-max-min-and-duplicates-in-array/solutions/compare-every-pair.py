def find_max_min_duplicates(nums: list[int]) -> list[list[int]]:
    greatest = smallest = nums[0]
    duplicates = []
    for i in range(len(nums)):
        value = nums[i]
        greatest = max(greatest, value)
        smallest = min(smallest, value)
        found = False
        for j in range(i + 1, len(nums)):
            if nums[j] == value:
                found = True
        if found and value not in duplicates:
            duplicates.append(value)
    duplicates.sort()
    return [[greatest, smallest], duplicates]
