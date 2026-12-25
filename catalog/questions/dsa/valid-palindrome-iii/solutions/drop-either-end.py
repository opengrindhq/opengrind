import sys


def is_k_palindrome(s: str, k: int) -> bool:
    # Every call takes at least one letter off, so calls nest at most len(s) deep.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), len(s) + 1000))

    def fits(piece, budget):
        # An empty piece or a single letter already reads the same both ways.
        if len(piece) <= 1:
            return True
        first, last = piece[0], piece[-1]
        if first == last:
            # The two ends are partners: both stay, for free.
            taken = first + last
            return fits(piece[1:-1], budget)
        if budget == 0:
            return False
        # The ends can't both stay. Remove the first, or else the last.
        taken = first
        if fits(piece[1:], budget - 1):
            return True
        taken = last
        return fits(piece[:-1], budget - 1)

    return fits(s, k)
