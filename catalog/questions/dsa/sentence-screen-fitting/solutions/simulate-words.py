def count_sentence_fits(sentence: list[str], rows: int, cols: int) -> int:
    n = len(sentence)
    copies = 0
    word = 0
    for line in range(rows):
        room = cols
        first = True
        while True:
            typed = sentence[word]
            # Every word on a line but the first needs a space before it.
            space = 0 if first else 1
            need = space + len(typed)
            if need > room:
                break
            room -= need
            first = False
            if word == n - 1:
                copies += 1
            word = (word + 1) % n
    return copies
