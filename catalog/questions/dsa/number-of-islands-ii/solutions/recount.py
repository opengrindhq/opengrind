SIDES = ((1, 0), (-1, 0), (0, 1), (0, -1))


def count_islands(n, m, positions):
    land = set()
    answers = []
    for r, c in positions:
        land.add((r, c))
        label = [[0] * m for _ in range(n)]  # every count starts from nothing
        islands = 0
        for i, j in [(i, j) for i in range(n) for j in range(m) if (i, j) in land]:
            if label[i][j] == 0:
                islands += 1
                flood = [(i, j)]
                for x, y in flood:  # the list grows as the flood spreads
                    label[x][y] = islands
                    flood += [(x + dx, y + dy) for dx, dy in SIDES
                              if (x + dx, y + dy) in land and label[x + dx][y + dy] == 0]
        answers.append(islands)
    return answers
