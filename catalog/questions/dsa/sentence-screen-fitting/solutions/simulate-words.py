def count_sentence_fits(sentence: list[str], rows: int, cols: int) -> int:
    n = len(sentence)
    copies = 0
    word = 0
    for _ in range(rows):
        room = cols
        first = True
        while True:
            need = len(sentence[word]) + (0 if first else 1)
            if need > room:
                break
            room -= need
            first = False
            if word == n - 1:
                copies += 1
            word = (word + 1) % n
    return copies
