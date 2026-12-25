def num_friend_requests(ages: list[int]) -> int:
    count = [0] * 121
    for age in ages:
        count[age] += 1
    total = 0
    for x in range(1, 121):
        if count[x] == 0:
            continue
        limit = x // 2 + 7  # y is a whole number, so rounding the limit down changes nothing
        for y in range(1, x + 1):
            if y <= limit or (y > 100 and x < 100):
                continue
            same_age = 1 if y == x else 0  # a person never asks themselves
            sent = count[x] * (count[y] - same_age)
            total += sent
    return total
