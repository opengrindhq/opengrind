def format_authors(authors: list[list[str]]) -> list[str]:
    # Wrong on purpose: one letter counter for the whole output.
    out = []
    letter = 0
    for number, row in enumerate(authors, start=1):
        out.append(f'{number}. {row[0]}')
        for book in row[1:]:
            out.append(f"{chr(ord('A') + letter)}. {book}")
            letter += 1
    return out
