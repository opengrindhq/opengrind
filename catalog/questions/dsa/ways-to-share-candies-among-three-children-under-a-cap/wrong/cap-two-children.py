def distribute_candies(n: int, limit: int) -> int:
    # Wrong on purpose: the first two children are capped, and the third takes whatever is left.
    count = 0
    for a in range(limit + 1):
        for b in range(limit + 1):
            if a + b <= n:
                count += 1
    return count
