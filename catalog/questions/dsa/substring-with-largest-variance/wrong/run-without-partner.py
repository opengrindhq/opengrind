def largest_variance(s: str) -> int:
    # Wrong on purpose: a run counts even when the second letter never appears in it.
    best = 0
    letters = sorted(set(s))
    for a in letters:
        for b in letters:
            if a == b:
                continue
            run = 0
            for c in s:
                run = max(run, 0) + (1 if c == a else -1 if c == b else 0)
                best = max(best, run)
    return best
