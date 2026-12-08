def collapse(row: str) -> str:
    while True:
        removed = False
        i = 0
        while i < len(row):
            j = i
            while j < len(row) and row[j] == row[i]:
                j += 1
            if j - i >= 3:
                row = row[:i] + row[j:]
                removed = True
                break
            i = j
        if not removed:
            return row


def find_min_step(board: str, hand: str) -> int:
    # Wrong on purpose: only insert a ball when it completes a run of three right away.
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
                lo = pos
                while lo > 0 and row[lo - 1] == ball:
                    lo -= 1
                hi = pos
                while hi < len(row) and row[hi] == ball:
                    hi += 1
                if hi - lo + 1 < 3:
                    continue
                best = min(best, 1 + solve(collapse(row[:pos] + ball + row[pos:]), left))
        memo[key] = best
        return best

    result = solve(collapse(board), "".join(sorted(hand)))
    return -1 if result == impossible else result
