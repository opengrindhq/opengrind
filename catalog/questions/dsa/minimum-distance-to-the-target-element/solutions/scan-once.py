def get_min_distance(nums: list[int], target: int, start: int) -> int:
    best = float("inf")
    for i, value in enumerate(nums):
        if value == target:
            distance = abs(i - start)
            best = min(best, distance)
    return best
