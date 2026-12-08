def maximum_candies(candies, k):
    for size in range(max(candies), 0, -1):
        if sum(c // size for c in candies) >= k:
            return size
    return 0
