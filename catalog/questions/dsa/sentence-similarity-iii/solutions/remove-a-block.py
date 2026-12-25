def are_sentences_similar(sentence1: str, sentence2: str) -> bool:
    a, b = sentence1.split(" "), sentence2.split(" ")
    if len(a) > len(b):
        a, b = b, a
    # b is the longer list. Cutting one run of words out of it must leave a.
    n = len(b)
    for i in range(n + 1):
        for j in range(i, n + 1):
            kept = b[:i] + b[j:]
            if kept == a:
                return True
    return False
