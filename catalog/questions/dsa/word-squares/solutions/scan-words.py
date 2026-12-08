def word_squares(words: list[str]) -> list[list[str]]:
    size = len(words[0])
    squares: list[list[str]] = []
    rows: list[str] = []

    def extend() -> None:
        k = len(rows)
        if k == size:
            squares.append(list(rows))
            return
        # Row k must start with the letters that column k already holds.
        prefix = "".join(row[k] for row in rows)
        for word in words:
            if word.startswith(prefix):
                rows.append(word)
                extend()
                rows.pop()

    extend()
    return squares
