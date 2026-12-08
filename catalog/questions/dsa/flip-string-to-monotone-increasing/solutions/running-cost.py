def min_flips_mono_incr(s: str) -> int:
    flips = 0  # fewest flips that leave the part read so far in order
    ones = 0  # the 1s read so far
    for c in s:
        if c == "1":
            ones += 1  # a 1 can stay where it is at no cost
        else:
            # Either flip this 0 to a 1, or flip every earlier 1 to a 0.
            flips = min(flips + 1, ones)
    return flips
