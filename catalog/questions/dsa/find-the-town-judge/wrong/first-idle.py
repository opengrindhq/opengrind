def find_judge(n, trust):
    trusts_given = [0] * (n + 1)
    for a, _ in trust:
        trusts_given[a] += 1
    for person in range(1, n + 1):
        if trusts_given[person] == 0:
            return person
    return -1
