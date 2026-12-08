def minimum_teachings(n: int, languages: list[list[int]], friendships: list[list[int]]) -> int:
    # Wrong on purpose: counts each failing friendship's two users separately, so a user in two failing friendships is taught twice over.
    known = [set(langs) for langs in languages]
    failing = [(u - 1, v - 1) for u, v in friendships if not known[u - 1] & known[v - 1]]
    best = None
    for lang in range(1, n + 1):
        cost = sum((lang not in known[a]) + (lang not in known[b]) for a, b in failing)
        if best is None or cost < best:
            best = cost
    return best
