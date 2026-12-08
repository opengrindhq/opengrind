def largest_merge(word1: str, word2: str) -> str:
    # Wrong on purpose: compares only the front letters, and on a tie takes the letter from word1.
    i = 0
    j = 0
    merged = []
    while i < len(word1) and j < len(word2):
        if word1[i] >= word2[j]:
            merged.append(word1[i])
            i += 1
        else:
            merged.append(word2[j])
            j += 1
    merged.append(word1[i:])
    merged.append(word2[j:])
    return "".join(merged)
