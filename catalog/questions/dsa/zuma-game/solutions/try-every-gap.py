import re

# (.) is any one ball, and \1\1+ is that same color two or more times again: three or more side by side.
GROUP = re.compile(r"(.)\1\1+")


def collapse(row: str) -> str:
    while True:
        shorter = GROUP.sub("", row, count=1)  # take out only the first such group
        if shorter == row:
            return row
        row = shorter  # the two sides now touch, so look again


def find_min_step(board: str, hand: str) -> int:
    impossible = float("inf")
    memo = {}

    def solve(row: str, rest: str) -> float:
        if not row:
            return 0
        if not rest:
            return impossible
        key = (row, rest)
        if key in memo:
            return memo[key]
        best = impossible
        for ball in sorted(set(rest)):
            idx = rest.index(ball)
            left = rest[:idx] + rest[idx + 1:]
            for pos in range(len(row) + 1):
                placed = row[:pos] + ball + row[pos:]
                after = collapse(placed)
                below = solve(after, left)
                turns = 1 + below
                best = min(best, turns)
        memo[key] = best
        return best

    result = solve(collapse(board), "".join(sorted(hand)))
    return -1 if result == impossible else result
