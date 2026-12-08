def is_it_possible(word1: str, word2: str) -> bool:
    for i in range(len(word1)):
        for j in range(len(word2)):
            swapped1 = word1[:i] + word2[j] + word1[i + 1:]
            swapped2 = word2[:j] + word1[i] + word2[j + 1:]
            if len(set(swapped1)) == len(set(swapped2)):
                return True
    return False
