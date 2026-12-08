def min_cost(nums: list[int], x: int) -> int:
    n = len(nums)
    best = list(nums)  # cheapest price found so far for each kind, with no shifts yet
    answer = sum(best)
    for k in range(1, n):
        # After k shifts, kind i sits on the chocolate that started at position (i - k) mod n.
        arrived = nums[n - k:] + nums[:n - k]
        best = [min(a, b) for a, b in zip(best, arrived)]
        answer = min(answer, k * x + sum(best))
    return answer
