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
                    lefts = ways(lo, i)
                    rights = ways(i + 1, hi)
                    for a in lefts:
                        for b in rights:
                            if ch == "+":
                                value = a + b
                            elif ch == "-":
                                value = a - b
                            else:
                                value = a * b
                            results.append(value)
        memo[key] = results
        return results

    return ways(0, len(expression))
