def largest_variance(s: str) -> int:
    best = 0
    letters = sorted(set(s))
    for a in letters:
        for b in letters:
            if a == b:
                continue
            # Only these two letters change a total; the others can be skipped.
            pair = [c for c in s if c == a or c == b]
            run = 0          # best total of a run ending here: a counts +1, b counts -1
            with_b = None    # the same, but only for runs that contain a b; None until one is seen
            for c in pair:
                if c == b:
                    run = max(run, 0) - 1
                    with_b = run
                else:
                    run = max(run, 0) + 1
                    if with_b is not None:
                        with_b += 1
                if with_b is not None and with_b > best:
                    best = with_b
    return best
