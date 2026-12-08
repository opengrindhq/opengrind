def min_cost(n: int, cuts: list[int]) -> int:
    # Wrong on purpose: the cut nearest the middle of each piece is always made first.
    def solve(lo: int, hi: int, inside: list[int]) -> int:
        if not inside:
            return 0
        middle = (lo + hi) / 2
        pick = min(inside, key=lambda c: (abs(c - middle), c))
        left = [c for c in inside if c < pick]
        right = [c for c in inside if c > pick]
        return (hi - lo) + solve(lo, pick, left) + solve(pick, hi, right)

    return solve(0, n, sorted(cuts))
