def is_it_possible(word1: str, word2: str) -> bool:
    # Wrong on purpose: assumes the letter swapped out always takes one distinct letter away from its word.
    count1 = [0] * 26
    count2 = [0] * 26
    for ch in word1:
        count1[ord(ch) - ord("a")] += 1
    for ch in word2:
        count2[ord(ch) - ord("a")] += 1
    distinct1 = sum(1 for c in count1 if c > 0)
    distinct2 = sum(1 for c in count2 if c > 0)
    for out1 in range(26):
        if count1[out1] == 0:
            continue
        for out2 in range(26):
            if count2[out2] == 0:
                continue
            new1 = distinct1 - 1 + (count1[out2] == 0)
            new2 = distinct2 - 1 + (count2[out1] == 0)
            if new1 == new2:
                return True
    return False
