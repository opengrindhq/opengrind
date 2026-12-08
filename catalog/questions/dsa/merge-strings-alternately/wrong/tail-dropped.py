def merge_alternately(word1: str, word2: str) -> str:
    # Wrong on purpose: pairs the letters with zip, so the leftover letters of the longer word are dropped.
    return "".join(a + b for a, b in zip(word1, word2))
