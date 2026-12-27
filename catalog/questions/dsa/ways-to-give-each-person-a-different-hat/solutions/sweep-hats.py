MOD = 10**9 + 7


def number_ways(hats: list[list[int]]) -> int:
    n = len(hats)
    likes = [[] for _ in range(41)]  # hat -> the people who like it
    for person, options in enumerate(hats):
        for hat in options:
            likes[hat].append(person)

    full = (1 << n) - 1
    # ways[mask]: ways to hand the hats seen so far to exactly the people in mask
    ways = [0] * (full + 1)
    ways[0] = 1
    for hat in range(1, 41):
        if not likes[hat]:  # nobody can take it
            continue
        # largest first, so ways[mask] doesn't count this hat yet
        for mask in range(full, -1, -1):
            if ways[mask] == 0:
                continue
            for person in likes[hat]:
                if not mask >> person & 1:
                    nxt = mask | 1 << person
                    before = ways[nxt]
                    ways[nxt] = total = (before + ways[mask]) % MOD
    return ways[full]
