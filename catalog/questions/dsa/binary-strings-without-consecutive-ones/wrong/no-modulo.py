def count_binary_strings(n: int) -> int:
    # Wrong on purpose: the same two counts, but the modulo is never applied.
    ending_zero, ending_one = 1, 1
    for _ in range(n - 1):
        ending_zero, ending_one = ending_zero + ending_one, ending_zero
    return ending_zero + ending_one
