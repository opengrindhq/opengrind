def count_words(s):
    words = s.split()
    answer = []
    for i, word in enumerate(words):
        count = 0
        for other in words:
            if other == word:
                count += 1
        if words.index(word) == i:
            answer.append(f"{word} {count}")
    return answer
