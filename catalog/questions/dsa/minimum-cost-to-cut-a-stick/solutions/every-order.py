from itertools import permutations


def min_cost(n: int, cuts: list[int]) -> int:
    best = None
    for order in permutations(cuts):
        pieces = [(0, n)]
        paid = []  # one entry per cut: its piece's start and end, what it costs, where it lands
        total = 0
        for cut in order:
            for index, (start, end) in enumerate(pieces):
                if start < cut < end:
                    length = end - start
                    total += length
                    paid.append((start, end, length, cut))
                    pieces[index:index + 1] = [(start, cut), (cut, end)]
                    break
        if best is None or total < best:
            best = total
    return best
