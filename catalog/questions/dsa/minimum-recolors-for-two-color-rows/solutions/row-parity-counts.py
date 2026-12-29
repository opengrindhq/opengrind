def min_recolors(grid: list[list[str]]) -> int:
    total = 0
    for row in grid:
        even = [0] * 26  # even[k]: how often color k sits at positions 0, 2, 4, ...
        odd = [0] * 26  # odd[k]: how often color k sits at positions 1, 3, 5, ...
        ne = no = 0
        for i, ch in enumerate(row):
            k = ord(ch) - 65
            if i % 2 == 0:
                even[k] += 1
                ne += 1
            else:
                odd[k] += 1
                no += 1
        # The cheapest pair of different colors: first for positions 0, 2, 4, ..., second for the rest.
        best, first, second = min(((ne - even[a]) + (no - odd[b]), a, b) for a in range(26) for b in range(26) if a != b)
        total += best
    return total
