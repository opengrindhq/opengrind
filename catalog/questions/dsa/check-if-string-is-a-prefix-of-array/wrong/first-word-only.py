def is_prefix_string(s: str, words: list[str]) -> bool:
    # Wrong on purpose: only checks the first word.
    return s.startswith(words[0])
