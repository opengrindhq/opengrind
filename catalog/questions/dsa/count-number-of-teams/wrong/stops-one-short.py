def num_teams(rating):
    # Wrong on purpose: the scan for the right-hand soldiers stops one soldier short, so the last soldier is never used.
    n = len(rating)
    total = 0
    for j in range(1, n - 1):
        left_lower = sum(1 for i in range(j) if rating[i] < rating[j])
        left_higher = j - left_lower
        right = range(j + 1, n - 1)
        right_higher = sum(1 for k in right if rating[k] > rating[j])
        right_lower = len(right) - right_higher
        total += left_lower * right_higher + left_higher * right_lower
    return total
