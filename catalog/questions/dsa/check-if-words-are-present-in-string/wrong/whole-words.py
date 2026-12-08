def words_present(s: str, words: list[str]) -> list[bool]:
    # Wrong on purpose: only whole pieces of text between spaces count.
    pieces = set(s.split())
    return [word in pieces for word in words]
