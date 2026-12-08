def min_recolors(grid: list[list[str]]) -> int:
    total = 0
    for row in grid:
        even = [0] * 26
        odd = [0] * 26
        ne = no = 0
        for i, ch in enumerate(row):
            k = ord(ch) - 65
            if i % 2 == 0:
                even[k] += 1
                ne += 1
            else:
                odd[k] += 1
                no += 1
        best = min((ne - even[a]) + (no - odd[b]) for a in range(26) for b in range(26) if a != b)
        total += best
    return total
