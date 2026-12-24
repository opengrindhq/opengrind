def smallest_distance_pair(nums: list[int], k: int) -> int:
    n = len(nums)
    gaps = []
    for i in range(n):
        first = nums[i]
        for j in range(i + 1, n):
            gaps.append(abs(first - nums[j]))
    ordered = sorted(gaps)
    position = k - 1  # places count from 1, positions from 0
    return ordered[position]
