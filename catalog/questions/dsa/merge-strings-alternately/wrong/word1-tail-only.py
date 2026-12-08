def merge_alternately(word1: str, word2: str) -> str:
    # Wrong on purpose: loops over the first word only, so leftover letters of the second word are lost.
    out = []
    for i in range(len(word1)):
        out.append(word1[i])
        if i < len(word2):
            out.append(word2[i])
    return "".join(out)
