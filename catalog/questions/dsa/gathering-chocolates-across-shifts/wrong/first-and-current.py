def min_cost(nums: list[int], x: int) -> int:
    # Wrong on purpose: each kind is bought either at its own position or where it sits after the
    # current number of shifts. Earlier shifts are never considered.
    n = len(nums)
    answer = None
    for k in range(n):
        total = k * x
        for kind in range(n):
            total += min(nums[kind], nums[(kind - k) % n])
        if answer is None or total < answer:
            answer = total
    return answer
