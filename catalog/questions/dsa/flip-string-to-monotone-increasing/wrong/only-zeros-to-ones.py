def min_flips_mono_incr(s: str) -> int:
    # Wrong on purpose: only 0s are ever flipped, so every 0 after the first 1 is counted.
    seen_one = False
    flips = 0
    for c in s:
        if c == "1":
            seen_one = True
        elif seen_one:
            flips += 1
    return flips
