def minimize_the_difference(mat: list[list[int]], target: int) -> int:
    def pick(r: int, total: int) -> int:
        # The smallest gap we can end with, when rows before r are used and add up to `total`.
        if r == len(mat):
            gap = abs(target - total)
            return gap
        best = float("inf")
        for value in mat[r]:
            best = min(best, pick(r + 1, total + value))
        return best

    return pick(0, 0)
