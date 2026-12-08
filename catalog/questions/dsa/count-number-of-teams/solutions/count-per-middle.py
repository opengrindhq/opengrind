def num_teams(rating):
    n = len(rating)
    total = 0
    # Every team has a middle soldier. Count the teams that have this one in the middle, for each soldier.
    for j in range(1, n - 1):
        left_lower = sum(1 for i in range(j) if rating[i] < rating[j])
        left_higher = j - left_lower
        right_higher = sum(1 for k in range(j + 1, n) if rating[k] > rating[j])
        right_lower = (n - 1 - j) - right_higher
        total += left_lower * right_higher + left_higher * right_lower
    return total
