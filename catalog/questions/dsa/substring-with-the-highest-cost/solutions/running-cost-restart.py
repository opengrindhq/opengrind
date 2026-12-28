def highest_substring_cost(s: str, chars: str, vals: list[int]) -> int:
    custom = dict(zip(chars, vals))
    best = 0
    running = 0
    for ch in s:
        cost = custom[ch] if ch in custom else ord(ch) - ord("a") + 1
        # A negative running cost would only lower the next piece, so start fresh from zero instead.
        carried = max(running, 0)
        running = carried + cost
        best = max(best, running)
    return best
