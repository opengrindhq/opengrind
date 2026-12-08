def can_reach(s: str, min_jump: int, max_jump: int) -> bool:
    # Wrong on purpose: always takes the nearest zero in range, and never goes back to try another.
    n = len(s)
    i = 0
    while True:
        nxt = None
        for j in range(i + min_jump, min(i + max_jump, n - 1) + 1):
            if s[j] == "0":
                nxt = j
                break
        if nxt is None:
            return False
        if nxt == n - 1:
            return True
        i = nxt
