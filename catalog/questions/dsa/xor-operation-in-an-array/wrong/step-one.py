def xor_operation(n: int, start: int) -> int:
    # Wrong on purpose: step by 1 instead of 2.
    result = 0
    for i in range(n):
        result ^= start + i
    return result
