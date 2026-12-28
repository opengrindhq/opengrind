def max_score(grid: list[list[int]]) -> int:
    choices = [sorted(set(row), reverse=True) for row in grid]  # each row's different values
    used = set()

    # The best final sum when the rows before r have added up to total.
    def pick(r, total):
        if r == len(grid):
            return total
        best = -1
        for v in choices[r]:
            if v not in used:
                used.add(v)
                best = max(best, pick(r + 1, total + v))
                used.remove(v)
        if best < 0:  # every value of this row is taken, so the row gives nothing
            best = pick(r + 1, total)
        return best

    return pick(0, 0)
