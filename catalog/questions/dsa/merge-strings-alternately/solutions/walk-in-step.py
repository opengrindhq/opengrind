def merge_alternately(word1: str, word2: str) -> str:
    out = []
    longer = max(len(word1), len(word2))
    for i in range(longer):
        if i < len(word1):
            out.append(word1[i])
        if i < len(word2):
            out.append(word2[i])
    return "".join(out)
