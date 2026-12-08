def number_of_points(nums: list[list[int]]) -> int:
    covered = set()
    for start, end in nums:
        for x in range(start, end + 1):
            covered.add(x)
    return len(covered)
