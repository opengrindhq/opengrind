def min_operations(n):
    ops = 0
    while n:
        if n % 2 == 0:
            n //= 2
        else:
            # Pick the move that leaves a multiple of 4, so the next bit is 0 and no move is wasted.
            down, up = n - 1, n + 1
            n = down if down % 4 == 0 else up
            ops += 1
    return ops
