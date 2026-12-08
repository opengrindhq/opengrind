def minimum_teachings(n: int, languages: list[list[int]], friendships: list[list[int]]) -> int:
    known = [set(langs) for langs in languages]
    # A friendship with no shared language needs both friends taught, so each of them is counted once.
    needy: set[int] = set()
    for u, v in friendships:
        a, b = u - 1, v - 1
        if not known[a] & known[b]:
            needy.add(a)
            needy.add(b)
    # Teaching one language costs the needy users who do not know it.
    return min(sum(1 for x in needy if lang not in known[x]) for lang in range(1, n + 1))
