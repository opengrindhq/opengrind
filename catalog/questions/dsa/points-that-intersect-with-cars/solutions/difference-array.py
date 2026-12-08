def number_of_points(nums: list[list[int]]) -> int:
    change = [0] * 102
    for start, end in nums:
        change[start] += 1
        change[end + 1] -= 1
    covered = 0
    cars_over_point = 0
    for x in range(1, 101):
        cars_over_point += change[x]
        if cars_over_point > 0:
            covered += 1
    return covered
