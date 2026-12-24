def count_sentence_fits(sentence: list[str], rows: int, cols: int) -> int:
    n = len(sentence)
    if max(len(word) for word in sentence) > cols:
        return 0
    # For a line that starts with each word: the word the next line starts with, and copies finished on it.
    next_start = [0] * n
    finished = [0] * n
    for start in range(n):
        room = cols
        word = start
        first = True
        while True:
            need = len(sentence[word]) + (0 if first else 1)
            if need > room:
                break
            room -= need
            first = False
            if word == n - 1:
                finished[start] += 1
            word = (word + 1) % n
        # The word that did not fit waits, and starts the next line.
        waiting = word
        next_start[start] = waiting
    copies = 0
    word = 0
    for line in range(rows):
        opener = word
        copies += finished[opener]
        word = next_start[opener]
    return copies
