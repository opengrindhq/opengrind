def find_content_children(g, s):
    # Wrong on purpose: each child takes the first cookie in the list that fits.
    used = [False] * len(s)
    count = 0
    for need in g:
        for j, size in enumerate(s):
            if not used[j] and size >= need:
                used[j] = True
                count += 1
                break
    return count
