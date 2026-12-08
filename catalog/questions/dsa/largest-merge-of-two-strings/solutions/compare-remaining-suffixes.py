def largest_merge(word1: str, word2: str) -> str:
    i = 0
    j = 0
    merged = []
    while i < len(word1) and j < len(word2):
        # The next letter comes from whichever remaining string is larger as a whole.
        if word1[i:] > word2[j:]:
            merged.append(word1[i])
            i += 1
        else:
            merged.append(word2[j])
            j += 1
    merged.append(word1[i:])
    merged.append(word2[j:])
    return "".join(merged)
