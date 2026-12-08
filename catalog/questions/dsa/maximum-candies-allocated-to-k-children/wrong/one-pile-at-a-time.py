def maximum_candies(candies, k):
    return max(c // k for c in candies)
