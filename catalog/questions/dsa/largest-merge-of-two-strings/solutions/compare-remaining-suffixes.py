def largest_merge(word1: str, word2: str) -> str:
    i = 0
    j = 0
    merged = []
    while i < len(word1) and j < len(word2):
        # What is left of each word. The larger one, as a whole string, gives the next letter.
        rest1 = word1[i:]
        rest2 = word2[j:]
        if rest1 > rest2:
            merged.append(word1[i])
            i += 1
        else:
            merged.append(word2[j])
            j += 1
    leftover = word1[i:] + word2[j:]
    merged.append(leftover)
    return "".join(merged)
