def append_characters(s: str, t: str) -> int:
    def is_subsequence(part: str) -> bool:
        it = iter(s)
        return all(c in it for c in part)

    for length in range(len(t), -1, -1):
        if is_subsequence(t[:length]):
            return len(t) - length
    return len(t)
