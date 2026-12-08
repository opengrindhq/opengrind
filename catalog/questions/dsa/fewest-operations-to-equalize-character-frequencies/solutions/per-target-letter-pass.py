def make_string_good(s: str) -> int:
    n = len(s)
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - 97] += 1
    best = 2 * n + 2  # above any real answer
    for f in range(1, n + 1):
        # Cheapest cost so far with the last letter cleared (no occurrences left) or kept at f.
        clear_cost, keep_cost = 0, best
        prev = 0  # occurrences of the last letter before this one
        for count in counts:
            # A cleared letter moves all its occurrences on, one step each, or deletes them.
            new_clear = min(clear_cost, keep_cost) + count
            # Keeping this letter at f: a short letter takes what it can from the letter before.
            from_clear = clear_cost + abs(count - f + min(prev, max(0, f - count)))
            from_keep = keep_cost + abs(count - f + min(max(0, prev - f), max(0, f - count)))
            clear_cost, keep_cost = new_clear, min(from_clear, from_keep)
            prev = count
        best = min(best, clear_cost, keep_cost)
    return best
