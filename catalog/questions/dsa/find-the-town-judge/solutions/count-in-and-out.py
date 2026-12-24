def find_judge(n: int, trust: list[list[int]]) -> int:
    trusts_given = [0] * (n + 1)
    trusts_received = [0] * (n + 1)
    for a, b in trust:
        trusts_given[a] += 1
        trusts_received[b] += 1
    needed = n - 1  # everybody except the judge
    for person in range(1, n + 1):
        if trusts_given[person] == 0 and trusts_received[person] == needed:
            return person
    return -1
