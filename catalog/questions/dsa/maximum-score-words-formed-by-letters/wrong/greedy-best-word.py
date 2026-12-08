def max_score_words(words, letters, score):
    available = [0] * 26
    for ch in letters:
        available[ord(ch) - 97] += 1

    def word_score(word):
        return sum(score[ord(ch) - 97] for ch in word)

    total = 0
    for word in sorted(words, key=word_score, reverse=True):
        need = [0] * 26
        for ch in word:
            need[ord(ch) - 97] += 1
        if all(need[k] <= available[k] for k in range(26)):
            for k in range(26):
                available[k] -= need[k]
            total += word_score(word)
    return total
