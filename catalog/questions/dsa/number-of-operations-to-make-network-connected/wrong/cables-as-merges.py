def make_connected(n: int, connections: list[list[int]]) -> int:
    # Wrong on purpose: treats every cable as joining two separate pieces, so a cable that closes a loop is miscounted.
    if len(connections) < n - 1:
        return -1
    return n - len(connections) - 1
