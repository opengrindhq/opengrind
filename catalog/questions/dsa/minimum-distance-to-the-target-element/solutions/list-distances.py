def get_min_distance(nums: list[int], target: int, start: int) -> int:
    distances = []
    for i, value in enumerate(nums):
        if value == target:
            distance = abs(i - start)
            distances.append(distance)
    best = min(distances)
    return best
