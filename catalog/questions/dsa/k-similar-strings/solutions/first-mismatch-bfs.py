def k_similarity(s1: str, s2: str) -> int:
    n = len(s1)
    frontier = {s1}
    seen = {s1}
    steps = 0
    while s2 not in frontier:
        nxt_level = set()
        for cur in frontier:
            letters = list(cur)
            # The leftmost wrong position must receive s2[i] from some later wrong position.
            i = 0
            while letters[i] == s2[i]:
                i += 1
            for j in range(i + 1, n):
                if letters[j] == s2[i] and letters[j] != s2[j]:
                    letters[i], letters[j] = letters[j], letters[i]
                    nxt = "".join(letters)
                    letters[i], letters[j] = letters[j], letters[i]
                    if nxt not in seen:
                        seen.add(nxt)
                        nxt_level.add(nxt)
        frontier = nxt_level
        steps += 1
    return steps
