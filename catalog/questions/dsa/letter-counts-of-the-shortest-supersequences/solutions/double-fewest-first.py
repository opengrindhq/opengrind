def shortest_supersequence_counts(words: list[str]) -> list[list[int]]:
    letters = sorted(set("".join(words)))
    index = {c: i for i, c in enumerate(letters)}
    m = len(letters)
    forced = 0  # letters with a word like aa: they must appear twice
    into = [0] * m  # into[v] marks the letters u with a word uv, u != v
    for w in words:
        a, b = index[w[0]], index[w[1]]
        if a == b:
            forced |= 1 << a
        else:
            into[b] |= 1 << a
    out = []
    # size: how many letters appear once. Start with as many as possible, so few are doubled.
    for size in range(m, -1, -1):
        sets = [s for s in range(1 << m) if s & forced == 0 and bin(s).count("1") == size]
        for once in sets:
            # Place the letters of once in order: each must have no arrow from one still left.
            left = once
            while left:
                first = -1
                for v in range(m):
                    if (left >> v) & 1 and (into[v] & left) == 0:
                        first = v
                        break
                if first == -1:
                    break
                left ^= 1 << first
            if left == 0:
                vec = [0] * 26
                for c, i in index.items():
                    vec[ord(c) - ord("a")] = 1 if (once >> i) & 1 else 2
                out.append(vec)
        if out:
            break
    return out
