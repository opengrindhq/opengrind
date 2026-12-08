def find_judge(n, trust):
    # Wrong on purpose: an empty list is taken to mean there is no judge, even for a town of one.
    if not trust:
        return -1
    trusts_given = [0] * (n + 1)
    trusts_received = [0] * (n + 1)
    for a, b in trust:
        trusts_given[a] += 1
        trusts_received[b] += 1
    for person in range(1, n + 1):
        if trusts_given[person] == 0 and trusts_received[person] == n - 1:
            return person
    return -1
