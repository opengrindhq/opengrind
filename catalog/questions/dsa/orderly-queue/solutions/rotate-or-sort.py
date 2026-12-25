def orderly_queue(s: str, k: int) -> str:
    if k >= 2:
        # Every order of the letters can be reached, so take the smallest order.
        return "".join(sorted(s))
    best = s
    for i in range(len(s)):
        # i moves send the first i letters to the back.
        front, rest = s[:i], s[i:]
        rotated = rest + front
        if rotated < best:
            best = rotated
    return best
