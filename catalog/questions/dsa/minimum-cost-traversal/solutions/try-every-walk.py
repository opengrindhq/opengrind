import sys


def min_cost_traversal(a: list[int], b: list[int], a_to_b: int, b_to_a: int) -> int:
    n = len(a)
    # A walk over n indexes nests n calls deep.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), n + 100))
    picks = [""] * n  # the array picked at each index of the walk being tried
    paid = [0] * n    # that walk's total up to and including each index

    def walk(i: int) -> int:
        # The cheapest finished walk that begins with the picks made before index i.
        if i == n:
            total = paid[n - 1]
            return total
        before = paid[i - 1] if i > 0 else 0
        last = picks[i - 1] if i > 0 else ""

        picks[i] = "a"
        paid[i] = before + a[i] + (b_to_a if last == "b" else 0)
        with_a = walk(i + 1)

        picks[i] = "b"
        paid[i] = before + b[i] + (a_to_b if last == "a" else 0)
        with_b = walk(i + 1)
        return min(with_a, with_b)

    best = walk(0)
    return best
