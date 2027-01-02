def format_authors(authors: list[list[str]]) -> list[str]:
    # First, every author's numbered line.
    out = []
    for number, row in enumerate(authors, start=1):
        out.append(f'{number}. {row[0]}')
    # Then slip each author's books in below that author's line.
    at = 0
    for number, row in enumerate(authors, start=1):
        at += 1
        for position, book in enumerate(row[1:]):
            letter = chr(ord('A') + position)
            out.insert(at, f'{letter}. {book}')
            at += 1
    return out
