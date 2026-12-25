def max_score_words(words, letters, score):
    available = [0] * 26
    for ch in letters:
        available[ord(ch) - 97] += 1
    best = 0
    for mask in range(1 << len(words)):  # each bit of mask says whether one word is written
        need = [0] * 26
        total = 0
        for i, word in enumerate(words):
            if mask >> i & 1:
                for ch in word:
                    need[ord(ch) - 97] += 1
                    total += score[ord(ch) - 97]
        fits = all(need[k] <= available[k] for k in range(26))
        if fits:
            best = max(best, total)
    return best
