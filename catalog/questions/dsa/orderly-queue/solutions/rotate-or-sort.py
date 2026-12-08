def orderly_queue(s, k):
    if k >= 2:
        # Any order of the letters can be reached, so the smallest string is the letters sorted.
        return "".join(sorted(s))
    # With k = 1 the only move is a rotation, so try every rotation.
    return min(s[i:] + s[:i] for i in range(len(s)))
