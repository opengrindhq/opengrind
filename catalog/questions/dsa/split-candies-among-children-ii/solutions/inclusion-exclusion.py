def distribute_candies(n: int, limit: int) -> int:
    over = limit + 1  # the fewest candies that break the limit
    count = 0
    # Put 0, 1, 2, then 3 children over the limit. `times` holds the sign and how many groups of children there are.
    for children, times in enumerate([1, -3, 3, -1]):
        left = n - children * over
        # Ways to share `left` candies among three children with no limit.
        ways = (left + 2) * (left + 1) // 2 if left >= 0 else 0
        count += times * ways
    return count
