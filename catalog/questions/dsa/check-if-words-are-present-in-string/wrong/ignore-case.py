def words_present(s: str, words: list[str]) -> list[bool]:
    # Wrong on purpose: ignores letter case.
    lowered = s.lower()
    return [word.lower() in lowered for word in words]
