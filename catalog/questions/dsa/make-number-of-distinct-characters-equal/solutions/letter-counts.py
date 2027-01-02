def is_it_possible(word1: str, word2: str) -> bool:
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
            if out1 == out2:
                lost1 = gained1 = lost2 = gained2 = 0
            else:
                lost1 = 1 if count1[out1] == 1 else 0
                gained1 = 1 if count1[out2] == 0 else 0
                lost2 = 1 if count2[out2] == 1 else 0
                gained2 = 1 if count2[out1] == 0 else 0
            new1 = distinct1 - lost1 + gained1
            new2 = distinct2 - lost2 + gained2
            if new1 == new2:
                return True
    return False
