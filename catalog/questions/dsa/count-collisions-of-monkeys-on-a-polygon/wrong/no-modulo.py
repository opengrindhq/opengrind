def monkey_move(n: int) -> int:
    # Wrong on purpose: forgets to reduce the answer modulo 10^9 + 7.
    return 2 ** n - 2
