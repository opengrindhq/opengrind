def distance(nums: list[int]) -> list[int]:
    arr = []
    for i, value in enumerate(nums):
        total = 0
        for j, other in enumerate(nums):
            if other == value:
                total += abs(i - j)  # adds 0 when j is i itself
        arr.append(total)
    return arr
