def min_window_subsequence(s1, s2):
    need = {}
    for ch in s2:
        need[ch] = need.get(ch, 0) + 1
    counts = {}
    missing = len(s2)
    best = ""
    left = 0
    for right, ch in enumerate(s1):
        if ch in need:
            counts[ch] = counts.get(ch, 0) + 1
            if counts[ch] <= need[ch]:
                missing -= 1
        while missing == 0:
            window = s1[left:right + 1]
            if not best or len(window) < len(best):
                best = window
            out = s1[left]
            left += 1
            if out in need:
                counts[out] -= 1
                if counts[out] < need[out]:
                    missing += 1
    return best
