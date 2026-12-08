def maximum_wealth(accounts):
    # Wrong on purpose: the totals are taken down the columns instead of across the rows.
    cols = len(accounts[0])
    totals = [sum(row[j] for row in accounts) for j in range(cols)]
    return max(totals)
