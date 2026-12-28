def distribute_candies(n: int, limit: int) -> int:
    count = 0
    for first in range(n + 1):
        rest = n - first  # candies for the other two children
        for second in range(rest + 1):
            third = rest - second
            if first <= limit and second <= limit and third <= limit:
                count += 1
    return count
