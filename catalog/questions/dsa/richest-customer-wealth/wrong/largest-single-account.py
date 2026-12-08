def maximum_wealth(accounts):
    # Wrong on purpose: the largest single balance is taken as the wealth.
    return max(max(row) for row in accounts)
