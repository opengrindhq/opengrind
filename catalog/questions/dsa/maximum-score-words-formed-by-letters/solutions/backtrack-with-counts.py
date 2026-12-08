def max_score_words(words, letters, score):
    available = [0] * 26
    for ch in letters:
        available[ord(ch) - 97] += 1
    word_letters = [[ord(ch) - 97 for ch in word] for word in words]
    word_scores = [sum(score[k] for k in letters_of_word) for letters_of_word in word_letters]
    best = 0

    def walk(start, total):
        nonlocal best
        best = max(best, total)
        for j in range(start, len(words)):
            used = []
            fits = True
            for k in word_letters[j]:
                available[k] -= 1
                used.append(k)
                if available[k] < 0:
                    fits = False
                    break
            if fits:
                walk(j + 1, total + word_scores[j])
            for k in used:
                available[k] += 1

    walk(0, 0)
    return best
