def largest_merge(word1: str, word2: str) -> str:
    # Wrong on purpose: compares only the front letters, and on a tie takes the letter from word1.
    i = 0
    j = 0
    merged = []
    while i < len(word1) and j < len(word2):
        front1 = word1[i]
        front2 = word2[j]
        if front1 >= front2:
            merged.append(front1)
            i += 1
        else:
            merged.append(front2)
            j += 1
    leftover = word1[i:] + word2[j:]
    merged.extend(leftover)
    return "".join(merged)
