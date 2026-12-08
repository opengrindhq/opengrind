def shortest_supersequence_counts(words: list[str]) -> list[list[int]]:
    # Wrong on purpose: every letter on a loop of words is doubled, which can make the string longer than needed.
    letters = sorted(set("".join(words)))
    out_edges = {c: set() for c in letters}
    for w in words:
        if w[0] != w[1]:
            out_edges[w[0]].add(w[1])
    doubled = {w[0] for w in words if w[0] == w[1]}
    for c in letters:
        # c is on a loop when following the words from c leads back to c.
        stack = list(out_edges[c])
        seen = set()
        while stack:
            x = stack.pop()
            if x == c:
                doubled.add(c)
                break
            if x not in seen:
                seen.add(x)
                stack.extend(out_edges[x])
    vec = [0] * 26
    for c in letters:
        vec[ord(c) - ord("a")] = 2 if c in doubled else 1
    return [vec]
