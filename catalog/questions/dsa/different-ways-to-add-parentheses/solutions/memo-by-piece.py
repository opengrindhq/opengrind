def diff_ways_to_compute(expression: str) -> list[int]:
    # The answer for each piece, keyed by where the piece starts and ends in the expression.
    memo = {}

    def ways(lo, hi):
        key = (lo, hi)
        if key in memo:
            return memo[key]
        piece = expression[lo:hi]
        results = []
        if piece.isdigit():
            results.append(int(piece))
        else:
            for i in range(lo, hi):
                ch = expression[i]
                if ch in "+-*":
                    for a in ways(lo, i):
                        for b in ways(i + 1, hi):
                            if ch == "+":
                                results.append(a + b)
                            elif ch == "-":
                                results.append(a - b)
                            else:
                                results.append(a * b)
        memo[key] = results
        return results

    return ways(0, len(expression))
