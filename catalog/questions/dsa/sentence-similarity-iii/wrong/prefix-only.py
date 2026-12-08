def are_sentences_similar(sentence1: str, sentence2: str) -> bool:
    # Wrong on purpose: only the start of the longer list is compared, so the inserted run must come last.
    a, b = sentence1.split(" "), sentence2.split(" ")
    if len(a) > len(b):
        a, b = b, a
    return all(a[i] == b[i] for i in range(len(a)))
