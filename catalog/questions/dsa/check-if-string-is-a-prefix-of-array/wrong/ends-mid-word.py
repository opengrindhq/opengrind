def is_prefix_string(s: str, words: list[str]) -> bool:
    # Wrong on purpose: only asks whether s starts the joined words, so it may stop mid-word.
    return "".join(words).startswith(s)
