def count_sentence_fits(sentence: list[str], rows: int, cols: int) -> int:
    n = len(sentence)
    copies = 0
    word = 0
    for _ in range(rows):
        room = cols
        while True:
            # Wrong on purpose: the space before each word after the first is never counted.
            need = len(sentence[word])
            if need > room:
                break
            room -= need
            if word == n - 1:
                copies += 1
            word = (word + 1) % n
    return copies
