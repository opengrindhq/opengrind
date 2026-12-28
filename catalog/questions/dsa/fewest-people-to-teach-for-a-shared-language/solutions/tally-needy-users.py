def minimum_teachings(n: int, languages: list[list[int]], friendships: list[list[int]]) -> int:
    known = [set(langs) for langs in languages]
    # When two friends share no language, both must end up knowing the one we teach.
    needy: set[int] = set()
    for u, v in friendships:
        shared = known[u - 1] & known[v - 1]
        if not shared:
            needy.add(u)
            needy.add(v)
    # Teaching a language costs one lesson for each needy user who does not know it.
    best = len(languages)
    for lang in range(1, n + 1):
        learners = [person for person in needy if lang not in known[person - 1]]
        cost = len(learners)
        if cost < best:
            best = cost
    return best
