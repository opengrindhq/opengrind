def orderly_queue(s, k):
    # Wrong on purpose: treats every k like k = 1, so the letters can only rotate.
    return min(s[i:] + s[:i] for i in range(len(s)))
