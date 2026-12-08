def find_judge(n: int, trust: list[list[int]]) -> int:
    for person in range(1, n + 1):
        if any(a == person for a, _ in trust):
            continue
        if sum(1 for _, b in trust if b == person) == n - 1:
            return person
    return -1
