def min_flips_mono_incr(s: str) -> int:
    flips = 0  # fewest flips that leave the part read so far in order
    ones = 0  # the 1s read so far
    for c in s:
        if c == "1":
            ones += 1  # a 1 can stay where it is at no cost
        else:
            flip_this = flips + 1  # this 0 becomes a 1, on top of the best so far
            keep_this = ones  # this 0 stays, so every earlier 1 becomes a 0
            flips = min(flip_this, keep_this)
    return flips
