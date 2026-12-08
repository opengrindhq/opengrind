def shortest_even_odd_product(nums: list[int], k: int) -> int:
    # Wrong on purpose: grow from the first element and stop at the first run that qualifies.
    evens = 0
    odds = 0
    for right, x in enumerate(nums):
        if x % 2 == 0:
            evens += 1
        else:
            odds += 1
        if evens * odds >= k:
            return right + 1
    return -1
