def count_closed_walks(n: int) -> int:
    def walks(vertex: int, steps_left: int) -> int:
        if steps_left == 0:
            return 1 if vertex == 0 else 0
        return sum(walks(nxt, steps_left - 1) for nxt in range(4) if nxt != vertex)
    return walks(0, n) % 1000000007
