def num_friend_requests(ages):
    # Wrong on purpose: a person exactly at the age limit is allowed through.
    total = 0
    n = len(ages)
    for i in range(n):
        for j in range(n):
            if i == j:
                continue
            x, y = ages[i], ages[j]
            if 2 * y < x + 14 or y > x or (y > 100 and x < 100):
                continue
            total += 1
    return total
