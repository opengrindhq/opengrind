def highest_substring_cost(s: str, chars: str, vals: list[int]) -> int:
    # Wrong on purpose: the best piece is taken to be a non-empty one, so the scan starts at the first letter.
    custom = dict(zip(chars, vals))

    def cost(ch: str) -> int:
        return custom[ch] if ch in custom else ord(ch) - ord("a") + 1

    running = best = cost(s[0])
    for ch in s[1:]:
        running = max(running, 0) + cost(ch)
        best = max(best, running)
    return best
