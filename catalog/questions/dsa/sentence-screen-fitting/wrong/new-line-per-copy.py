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
                # Wrong on purpose: a finished copy always starts a new line.
                copies += 1
                word = 0
                break
            word += 1
    return copies
