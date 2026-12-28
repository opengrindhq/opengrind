def clear_stars(s: str) -> str:
    stacks = [[] for _ in range(26)]
    removed = [False] * len(s)
    for i, ch in enumerate(s):
        if ch == "*":
            removed[i] = True
            for c in range(26):
                if stacks[c]:  # the first letter still waiting is the smallest
                    closest = stacks[c].pop()
                    removed[closest] = True
                    break
        else:
            stacks[ord(ch) - ord("a")].append(i)
    return "".join(ch for i, ch in enumerate(s) if not removed[i])
