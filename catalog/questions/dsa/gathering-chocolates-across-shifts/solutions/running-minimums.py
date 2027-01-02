def min_cost(nums: list[int], x: int) -> int:
    n = len(nums)
    best = list(nums)  # cheapest price seen for each kind, with no shifts yet
    unshifted = sum(best)
    answer = unshifted
    for k in range(1, n):
        # After k shifts, a kind sits on the chocolate that started k positions before it.
        arrived = nums[n - k:] + nums[:n - k]
        best = [min(a, b) for a, b in zip(best, arrived)]
        buying = sum(best)
        shifting = k * x
        total = buying + shifting
        answer = min(answer, total)
    return answer
