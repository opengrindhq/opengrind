def max_score_words(words, letters, score):
    available = [0] * 26
    for ch in letters:
        available[ord(ch) - 97] += 1

    def word_score(word):
        return sum(score[ord(ch) - 97] for ch in word)

    total = 0
    order = sorted(words, key=word_score, reverse=True)
    for word in order:
        free = available[:]
        gained = word_score(word)
        need = [0] * 26
        for ch in word:
            need[ord(ch) - 97] += 1
        fits = all(need[k] <= available[k] for k in range(26))
        if fits:
            for k in range(26):
                available[k] -= need[k]
            total += gained
    return total
