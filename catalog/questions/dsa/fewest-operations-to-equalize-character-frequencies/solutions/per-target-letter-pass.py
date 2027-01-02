def make_string_good(s: str) -> int:
    n = len(s)
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - 97] += 1
    present = [letter for letter in range(26) if counts[letter] > 0]
    too_much = 2 * n + 2  # above any real answer
    best = too_much
    for f in range(1, n + 1):
        # Cheapest cost so far with the last letter cleared (none left) or kept at f.
        # prev is how many of the last letter s has.
        clear_cost, keep_cost, prev = 0, too_much, 0
        for i, letter in enumerate(present):
            count = counts[letter]
            if i > 0 and present[i - 1] != letter - 1:
                # An absent letter lies between: filling it never saves anything, and nothing is passed on over it.
                clear_cost, keep_cost, prev = min(clear_cost, keep_cost), too_much, 0
            # Clearing costs one per occurrence, whether each is deleted or moved on.
            new_clear = min(clear_cost, keep_cost) + count
            short_by, extra = max(0, f - count), max(0, count - f)
            # A cleared letter can pass on all it had, a kept one only what it had above f.
            from_cleared, from_kept = min(prev, short_by), min(max(0, prev - f), short_by)
            after_cleared = clear_cost + extra + short_by - from_cleared
            after_kept = keep_cost + extra + short_by - from_kept
            new_keep = min(after_cleared, after_kept)
            clear_cost, keep_cost, prev = new_clear, new_keep, count
        total = min(clear_cost, keep_cost)
        best = min(best, total)
    return best
