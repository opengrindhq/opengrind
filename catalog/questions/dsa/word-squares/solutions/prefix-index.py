def word_squares(words: list[str]) -> list[list[str]]:
    size = len(words[0])
    # Every word filed under each of its prefixes, so a row can be looked up by the letters it must start with.
    by_prefix: dict[str, list[str]] = {}
    for word in words:
        for end in range(size + 1):
            by_prefix.setdefault(word[:end], []).append(word)
    squares: list[list[str]] = []
    rows: list[str] = []

    def extend() -> None:
        k = len(rows)
        if k == size:
            square = list(rows)
            squares.append(square)
            return
        # Row k must start with the letters that column k already holds.
        prefix = "".join(row[k] for row in rows)
        candidates = by_prefix.get(prefix, [])
        for word in candidates:
            rows.append(word)
            extend()
            rows.pop()

    extend()
    return squares
