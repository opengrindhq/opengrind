def word_squares(words: list[str]) -> list[list[str]]:
    size = len(words[0])
    by_prefix: dict[str, list[str]] = {}
    for word in words:
        for end in range(size + 1):
            by_prefix.setdefault(word[:end], []).append(word)
    squares: list[list[str]] = []
    rows: list[str] = []

    def extend() -> None:
        k = len(rows)
        if k == size:
            squares.append(list(rows))
            return
        prefix = "".join(row[k] for row in rows)
        for word in by_prefix.get(prefix, []):
            # Wrong on purpose: a word already used in this square is never used again.
            if word in rows:
                continue
            rows.append(word)
            extend()
            rows.pop()

    extend()
    return squares
