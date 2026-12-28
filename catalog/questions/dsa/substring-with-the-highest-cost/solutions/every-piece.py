def highest_substring_cost(s: str, chars: str, vals: list[int]) -> int:
    custom = dict(zip(chars, vals))
    best = 0  # the empty piece
    for start in range(len(s)):
        total = 0
        for end in range(start, len(s)):
            ch = s[end]
            cost = custom[ch] if ch in custom else ord(ch) - ord("a") + 1
            total += cost  # the piece from start to end
            best = max(best, total)
    return best
