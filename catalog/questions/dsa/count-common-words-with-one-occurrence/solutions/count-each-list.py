def count_words(words1: list[str], words2: list[str]) -> int:
    count1 = {}
    for w in words1:
        count1[w] = count1.get(w, 0) + 1
    count2 = {}
    for w in words2:
        count2[w] = count2.get(w, 0) + 1
    total = 0
    for word, c in count1.items():
        if c == 1 and count2.get(word, 0) == 1:
            total += 1
    return total
