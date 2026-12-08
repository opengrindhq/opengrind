def min_cost(nums: list[int], x: int) -> int:
    n = len(nums)
    answer = None
    for k in range(n):
        total = k * x
        for kind in range(n):
            # Every chocolate that kind could have been bought from during shifts 0 to k.
            total += min(nums[(kind - t) % n] for t in range(k + 1))
        if answer is None or total < answer:
            answer = total
    return answer
