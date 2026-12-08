def common_chars(words: list[str]) -> list[str]:
    # Wrong on purpose: a set keeps each common letter once, so repeats are lost.
    shared = set(words[0])
    for word in words[1:]:
        shared &= set(word)
    return sorted(shared)
