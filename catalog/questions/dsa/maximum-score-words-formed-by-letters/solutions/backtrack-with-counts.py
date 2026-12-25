def max_score_words(words, letters, score):
    available = [0] * 26
    for ch in letters:
        available[ord(ch) - 97] += 1
    best = 0

    def walk(start, total):
        nonlocal best
        best = max(best, total)
        for j in range(start, len(words)):
            used = []
            fits = True
            gained = 0
            for ch in words[j]:
                k = ord(ch) - 97
                available[k] -= 1
                used.append(k)
                gained += score[k]
                if available[k] < 0:  # this letter has run out
                    fits = False
                    break
            reached = total + gained
            if fits:
                walk(j + 1, reached)
            for k in used:  # give the letters back
                available[k] += 1

    walk(0, 0)
    return best
