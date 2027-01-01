def max_matched(g: list[int], s: list[int]) -> int:
    needs = sorted(g)
    used = [False] * len(s)
    count = 0
    for need in needs:
        parity = need % 2
        best = -1
        for j, size in enumerate(s):
            if not used[j] and size % 2 == parity and size >= need:
                if best == -1 or size < s[best]:
                    best = j
        if best != -1:
            used[best] = True
            count += 1
    return count
