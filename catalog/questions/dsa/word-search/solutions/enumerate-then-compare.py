def exist(board: list[list[str]], word: str) -> bool:
    rows, cols = len(board), len(board[0])

    def paths(path):
        if len(path) == len(word):
            yield path
            return
        r, c = path[-1]
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < rows and 0 <= nc < cols and (nr, nc) not in path:
                yield from paths(path + [(nr, nc)])

    for r in range(rows):
        for c in range(cols):
            for path in paths([(r, c)]):
                if all(board[y][x] == word[k] for k, (y, x) in enumerate(path)):
                    return True
    return False
