def find_content_children(g, s):
    used = [False] * len(s)
    count = 0
    for need in sorted(g):
        best = -1
        for j, size in enumerate(s):
            if not used[j] and size >= need and (best == -1 or size < s[best]):
                best = j
        if best != -1:
            used[best] = True
            count += 1
    return count
