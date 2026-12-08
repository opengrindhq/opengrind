class Polynomial:
    """Two running sums over the character codes give a start and a step."""

    def positions(self, item, bits, hashes):
        h1 = 0
        h2 = 0
        for ch in item:
            c = ord(ch)
            h1 = (h1 * 31 + c) % 1000000007
            h2 = (h2 * 131 + c) % 998244353
        step = h2 + 1
        return [(h1 + i * step) % bits for i in range(hashes)]


class SumHash:
    """The start is the total of the codes, and the step weighs each code by its place."""

    def positions(self, item, bits, hashes):
        h1 = 0
        weighted = 0
        for index, ch in enumerate(item):
            c = ord(ch)
            h1 += c
            weighted += c * (index + 1)
        step = 1 + weighted
        return [(h1 + i * step) % bits for i in range(hashes)]


STRATEGIES = {"polynomial": Polynomial(), "sum": SumHash()}
