def best_guess(n: int, rival: int) -> int:
    # Wrong on purpose: take whichever end of the range is farther from the rival's number.
    if rival - 1 > n - rival:
        return 1
    return n
