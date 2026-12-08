def is_prefix_string(s: str, words: list[str]) -> bool:
    pos = 0
    for word in words:
        if not s.startswith(word, pos):
            return False
        pos += len(word)
        if pos == len(s):
            return True
    return False
