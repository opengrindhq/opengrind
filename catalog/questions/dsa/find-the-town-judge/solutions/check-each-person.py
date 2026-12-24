def find_judge(n: int, trust: list[list[int]]) -> int:
    needed = n - 1  # everybody except the judge
    for person in range(1, n + 1):
        trusts_someone = any(a == person for a, _ in trust)
        if trusts_someone:
            continue
        received = sum(1 for _, b in trust if b == person)
        if received == needed:
            return person
    return -1
