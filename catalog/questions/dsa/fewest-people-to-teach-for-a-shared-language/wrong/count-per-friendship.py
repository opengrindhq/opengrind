def minimum_teachings(n: int, languages: list[list[int]], friendships: list[list[int]]) -> int:
    # Wrong on purpose: counts each failing friendship's two users separately, so a user in two failing friendships is taught twice over.
    known = [set(langs) for langs in languages]
    failing = [(u, v) for u, v in friendships if not known[u - 1] & known[v - 1]]
    best = None
    for lang in range(1, n + 1):
        counted = [person for pair in failing for person in pair if lang not in known[person - 1]]
        cost = len(counted)
        if best is None or cost < best:
            best = cost
    return best
