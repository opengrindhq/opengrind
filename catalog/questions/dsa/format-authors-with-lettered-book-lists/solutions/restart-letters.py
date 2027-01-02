def format_authors(authors: list[list[str]]) -> list[str]:
    out = []
    for number, row in enumerate(authors, start=1):
        out.append(f'{number}. {row[0]}')
        # position counts the books before this one, so it starts at 0 for each author.
        for position, book in enumerate(row[1:]):
            letter = chr(ord('A') + position)
            out.append(f'{letter}. {book}')
    return out
