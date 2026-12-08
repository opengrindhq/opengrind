def clear_stars(s: str) -> str:
    # Wrong on purpose: a star takes the earliest copy of the smallest letter to its left, not the closest one.
    queues = [[] for _ in range(26)]
    removed = [False] * len(s)
    for i, ch in enumerate(s):
        if ch == "*":
            removed[i] = True
            for c in range(26):
                if queues[c]:
                    removed[queues[c].pop(0)] = True
                    break
        else:
            queues[ord(ch) - ord("a")].append(i)
    return "".join(ch for i, ch in enumerate(s) if not removed[i])
