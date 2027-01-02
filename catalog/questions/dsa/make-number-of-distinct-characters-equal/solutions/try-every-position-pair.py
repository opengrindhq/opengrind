def is_it_possible(word1: str, word2: str) -> bool:
    for i in range(len(word1)):
        for j in range(len(word2)):
            swapped1 = word1[:i] + word2[j] + word1[i + 1:]
            swapped2 = word2[:j] + word1[i] + word2[j + 1:]
            new1 = len(set(swapped1))
            new2 = len(set(swapped2))
            if new1 == new2:
                return True
    return False
