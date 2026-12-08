def count_islands(n, m, positions):
    land = set()
    islands = 0
    answers = []
    for r, c in positions:
        if (r, c) not in land:
            touching = 0
            for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                if (nr, nc) in land:
                    touching += 1
            land.add((r, c))
            islands += 1 - touching
        answers.append(islands)
    return answers
