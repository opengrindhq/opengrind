from collections import Counter


def shortest_substrings(arr: list[str]) -> list[str]:
    # The distinct substrings of each string, and how many strings contain each one.
    subs = []
    owners = Counter()
    for w in arr:
        held = {w[a:b] for a in range(len(w)) for b in range(a + 1, len(w) + 1)}
        subs.append(held)
        owners.update(held)
    answer = []
    for mine in subs:
        # Shortest first, then alphabetical: the first one held by a single string is the answer.
        cand = sorted(mine, key=lambda t: (len(t), t))
        best = ""
        for sub in cand:
            count = owners[sub]
            if count == 1:
                best = sub
                break
        answer.append(best)
    return answer
