from collections import Counter


def shortest_substrings(arr: list[str]) -> list[str]:
    # The distinct substrings of each string, and how many strings contain each one.
    subs = [{w[i:j] for i in range(len(w)) for j in range(i + 1, len(w) + 1)} for w in arr]
    owners = Counter()
    for s in subs:
        owners.update(s)
    answer = []
    for mine in subs:
        best = ""
        # Shortest first, then alphabetical: the first one held by a single string is the answer.
        for sub in sorted(mine, key=lambda t: (len(t), t)):
            if owners[sub] == 1:
                best = sub
                break
        answer.append(best)
    return answer
