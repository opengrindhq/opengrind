def is_prefix_string(s: str, words: list[str]) -> bool:
    # Wrong on purpose: demands that all the words are used.
    return "".join(words) == s
