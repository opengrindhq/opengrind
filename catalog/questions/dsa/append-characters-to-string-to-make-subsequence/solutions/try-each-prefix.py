def append_characters(s: str, t: str) -> int:
    def is_subsequence(part: str) -> bool:
        # The iterator never goes back, so each letter is looked for after the one before it.
        it = iter(s)
        return all(c in it for c in part)

    for length in range(len(t), -1, -1):
        prefix = t[:length]
        if is_subsequence(prefix):
            return len(t) - length
    return len(t)
