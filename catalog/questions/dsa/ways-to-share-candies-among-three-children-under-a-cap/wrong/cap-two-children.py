def distribute_candies(n: int, limit: int) -> int:
    # Wrong on purpose: the first two children are held to the limit, and the third takes whatever is left over.
    count = 0
    for first in range(limit + 1):
        for second in range(limit + 1):
            third = n - first - second
            if third >= 0:
                count += 1
    return count
