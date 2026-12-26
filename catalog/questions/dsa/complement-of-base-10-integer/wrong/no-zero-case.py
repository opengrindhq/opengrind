def bitwise_complement(n: int) -> int:
    # Wrong on purpose: no special case for 0, so its run of ones is empty and the answer is 0 instead of 1.
    power = 1
    while power <= n:
        power *= 2
    mask = power - 1
    answer = n ^ mask
    return answer
