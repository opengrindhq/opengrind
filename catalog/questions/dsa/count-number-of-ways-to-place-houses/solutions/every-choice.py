def count_house_placements(n):
    mod = 10**9 + 7

    def patterns(plots):
        """How many ways the first `plots` plots of one side can be filled."""
        if plots == 0:
            return 1  # no plot is left to choose for: one finished pattern
        empty = patterns(plots - 1)  # the last plot is left empty
        house = patterns(max(plots - 2, 0))  # a house on the last plot, so the plot before it stays empty
        total = (empty + house) % mod
        return total

    side = patterns(n)
    return side * side % mod
