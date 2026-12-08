def hamming_weight(n: int) -> int:
    # Wrong on purpose: the loop guard should be n != 0, so a lone 1 bit is never counted.
    count = 0
    while n > 1:
        n &= n - 1
        count += 1
    return count
