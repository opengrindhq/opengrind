def are_sentences_similar(sentence1: str, sentence2: str) -> bool:
    # Wrong on purpose: runs the same start-and-end scan over characters, so an insertion can be glued to a word.
    a, b = sentence1, sentence2
    if len(a) > len(b):
        a, b = b, a
    front = 0
    while front < len(a) and a[front] == b[front]:
        front += 1
    back = 0
    while back < len(a) - front and a[-1 - back] == b[-1 - back]:
        back += 1
    return front + back == len(a)
