def format_authors(authors: list[list[str]]) -> list[str]:
    out = []
    for number, row in enumerate(authors, start=1):
        out.append(f'{number}. {row[0]}')
        for position, book in enumerate(row[1:]):
            out.append(f"{chr(ord('A') + position)}. {book}")
    return out
