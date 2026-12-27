def sparse_search(words: list[str], target: str) -> int:
    lo, hi = 0, len(words) - 1
    while lo <= hi:
        mid = (lo + hi) // 2
        near = mid
        # Step back to the nearest word, but never past lo.
        while near >= lo and words[near] == '':
            near -= 1
        if near < lo:
            lo = mid + 1  # no word between lo and mid
            continue
        word = words[near]
        if word == target:
            return near
        if word < target:
            lo = mid + 1
        else:
            hi = near - 1
    return -1
