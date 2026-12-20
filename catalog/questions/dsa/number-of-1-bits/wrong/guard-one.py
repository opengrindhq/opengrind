def hamming_weight(n: int) -> int:
    # Wrong on purpose: the loop guard should be n != 0. When n is 1 the loop never runs, so it returns 0.
    count = 0
    while n > 1:
        n &= n - 1
        count += 1
    return count
