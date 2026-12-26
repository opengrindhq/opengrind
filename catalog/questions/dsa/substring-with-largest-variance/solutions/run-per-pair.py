def largest_variance(s: str) -> int:
    best = 0
    letters = sorted(set(s))
    for a in letters:
        for b in letters:
            if a == b:
                continue
            run = 0          # best total of a run ending here: a counts +1, b counts -1
            with_b = None    # the same, but only for runs that contain a b; None until one is seen
            for i, c in enumerate(s):
                if c != a and c != b:
                    continue
                before = run if run > 0 else 0    # a run below zero is dropped, so it brings 0
                if c == b:
                    run = before - 1
                    with_b = run
                else:
                    run = before + 1
                    if with_b is not None:
                        with_b += 1
                if with_b is not None and with_b > best:
                    best = with_b
    return best
