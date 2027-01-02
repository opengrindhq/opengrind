def min_cost(nums: list[int], x: int) -> int:
    n = len(nums)
    answer = None
    for k in range(n):
        cheapest = []
        for kind in range(n):
            # Every price this kind has had during shifts 0 to k.
            price = nums[kind]
            for t in range(1, k + 1):
                price = min(price, nums[(kind - t) % n])
            cheapest.append(price)
        buying = sum(cheapest)
        shifting = k * x
        total = buying + shifting
        if answer is None or total < answer:
            answer = total
    return answer
