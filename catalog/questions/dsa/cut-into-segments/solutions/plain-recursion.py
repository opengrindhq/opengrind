import sys


def max_segments(n: int, x: int, y: int, z: int) -> int:
    # Pieces of length 1 make the recursion n calls deep; raise the limit if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), n + 100))

    def most_pieces(rest):
        # Most pieces that use up exactly `rest`, or -1 if it can't be cut exactly.
        if rest == 0:
            return 0
        most = -1
        for piece in (x, y, z):
            if piece <= rest:
                left = rest - piece
                after = most_pieces(left)  # pieces in what is left
                if after >= 0:
                    count = after + 1
                    most = max(most, count)
        return most

    result = most_pieces(n)
    return result
