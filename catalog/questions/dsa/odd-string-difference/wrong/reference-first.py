def odd_string(words: list[str]) -> str:
    # Wrong on purpose: assumes the first word has the normal gaps.
    def gaps(w: str) -> tuple[int, ...]:
        return tuple(ord(w[i + 1]) - ord(w[i]) for i in range(len(w) - 1))

    reference = gaps(words[0])
    for w in words[1:]:
        if gaps(w) != reference:
            return w
    return ""
