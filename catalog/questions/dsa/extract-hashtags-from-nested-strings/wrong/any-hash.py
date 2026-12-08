def extract_hashtag_strings(rows: list[list[str]]) -> list[str]:
    # Wrong on purpose: any hash sign counts, even inside a word or at the end.
    return [s for row in rows for s in row if '#' in s]
