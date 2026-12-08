def xor_operation(n: int, start: int) -> int:
    # Wrong on purpose: add the values instead of XOR-ing them.
    return sum(start + 2 * i for i in range(n))
