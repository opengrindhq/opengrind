def distribute_candies(n: int, limit: int) -> int:
    count = 0
    for first in range(n + 1):
        for second in range(n + 1 - first):
            third = n - first - second
            if first <= limit and second <= limit and third <= limit:
                count += 1
    return count
