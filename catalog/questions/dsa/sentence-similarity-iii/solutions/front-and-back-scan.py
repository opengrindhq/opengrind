def are_sentences_similar(sentence1: str, sentence2: str) -> bool:
    a, b = sentence1.split(" "), sentence2.split(" ")
    if len(a) > len(b):
        a, b = b, a
    # a is the shorter list. Match its words from the start, then the rest of them from the end.
    m, n = len(a), len(b)
    front = back = 0
    while front < m:
        x, y = a[front], b[front]
        if x != y:
            break
        front += 1
    rest = m - front  # the words the end still has to match, so none is counted twice
    while back < rest:
        i, j = m - 1 - back, n - 1 - back
        x, y = a[i], b[j]
        if x != y:
            break
        back += 1
    return front + back == m
