def is_prefix_string(s: str, words: list[str]) -> bool:
    # Wrong on purpose: only asks whether the joined words start with s, so s may end inside a word.
    return "".join(words).startswith(s)
