def orderly_queue(s: str, k: int) -> str:
    n = len(s)
    if k == 1:
        # Only the first letter may move, so n - 1 moves show every string there is.
        best = s
        for turn in range(1, n):
            s = s[1:] + s[0]
            best = min(best, s)
        return best
    for round_no in range(1, n):
        for move in range(1, n + 1):
            # Send the smaller of the front two, so the larger stays in front. The last move sends that one too.
            spot = 1 if move < n and s[1] < s[0] else 0
            sent = s[spot]
            s = s[:spot] + s[spot + 1:] + sent
    return s
