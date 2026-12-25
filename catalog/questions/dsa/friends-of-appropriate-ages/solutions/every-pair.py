def num_friend_requests(ages: list[int]) -> int:
    n = len(ages)
    total = 0
    for i in range(n):
        x = ages[i]
        limit = x // 2 + 7  # y is a whole number, so rounding the limit down changes nothing
        sent = 0
        for j in range(n):
            y = ages[j]
            if i == j or y <= limit or y > x or (y > 100 and x < 100):
                continue
            sent += 1
        total += sent
    return total
