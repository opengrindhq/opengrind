def min_insertions(s: str) -> int:
    def cost(piece):
        # An empty piece or a single letter already reads the same both ways.
        if len(piece) <= 1:
            return 0
        first, last = piece[0], piece[-1]
        if first == last:
            # The two ends are partners, so both are dealt with for free.
            dropped = first + last
            inside = cost(piece[1:-1])
            result = inside
        else:
            # A copy of the first letter goes at the end.
            dropped = first
            tail = cost(piece[1:])
            # Or a copy of the last letter goes at the front.
            dropped = last
            head = cost(piece[:-1])
            result = 1 + min(tail, head)
        return result

    return cost(s)
