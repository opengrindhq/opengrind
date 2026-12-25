def maximum_candies(candies: list[int], k: int) -> int:
    # From the largest pile down: the first size that feeds k children is the largest that does.
    for size in range(max(candies), 0, -1):
        shares = sum(c // size for c in candies)
        if shares >= k:
            return size
    return 0
