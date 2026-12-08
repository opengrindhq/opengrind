def are_sentences_similar(sentence1: str, sentence2: str) -> bool:
    a, b = sentence1.split(" "), sentence2.split(" ")
    if len(a) > len(b):
        a, b = b, a
    # a is the shorter list. Words that match from its start, then words that match from its end.
    front = 0
    while front < len(a) and a[front] == b[front]:
        front += 1
    back = 0
    while back < len(a) - front and a[-1 - back] == b[-1 - back]:
        back += 1
    return front + back == len(a)
