def num_friend_requests(ages):
    count = [0] * 121
    for age in ages:
        count[age] += 1
    total = 0
    for x in range(1, 121):
        if count[x] == 0:
            continue
        for y in range(1, x + 1):
            # Half of x plus seven, doubled to stay in whole numbers.
            if 2 * y <= x + 14 or (y > 100 and x < 100):
                continue
            same_age = 1 if y == x else 0  # a person never asks themselves
            total += count[x] * (count[y] - same_age)
    return total
