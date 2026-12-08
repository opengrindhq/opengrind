def largest_variance(s: str) -> int:
    # Wrong on purpose: once b has been seen, it stays "seen" after the run restarts.
    best = 0
    letters = sorted(set(s))
    for a in letters:
        for b in letters:
            if a == b:
                continue
            run = 0
            seen_b = False
            for c in s:
                if c == a:
                    run += 1
                elif c == b:
                    run -= 1
                    seen_b = True
                if seen_b:
                    best = max(best, run)
                if run < 0:
                    run = 0
    return best
