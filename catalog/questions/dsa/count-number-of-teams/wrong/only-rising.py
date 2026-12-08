def num_teams(rating):
    # Wrong on purpose: counts only the teams whose ratings rise, and forgets the teams that fall.
    n = len(rating)
    total = 0
    for j in range(1, n - 1):
        left_lower = sum(1 for i in range(j) if rating[i] < rating[j])
        right_higher = sum(1 for k in range(j + 1, n) if rating[k] > rating[j])
        total += left_lower * right_higher
    return total
