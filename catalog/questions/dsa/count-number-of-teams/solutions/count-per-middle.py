def num_teams(rating):
    n = len(rating)
    total = 0
    # Every team has one middle soldier, so count the teams around each of them.
    for j in range(1, n - 1):
        mid = rating[j]
        left_lower = 0
        right_higher = 0
        for i in range(j):
            if rating[i] < mid:
                left_lower += 1
        for k in range(j + 1, n):
            if rating[k] > mid:
                right_higher += 1
        left_higher = j - left_lower
        right_lower = (n - 1 - j) - right_higher
        rising = left_lower * right_higher
        falling = left_higher * right_lower
        teams = rising + falling
        total += teams
    return total
