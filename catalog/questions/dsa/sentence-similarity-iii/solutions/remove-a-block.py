def are_sentences_similar(sentence1: str, sentence2: str) -> bool:
    a, b = sentence1.split(" "), sentence2.split(" ")
    if len(a) < len(b):
        a, b = b, a
    # a is the longer list. Removing one run of words from it must leave b.
    for i in range(len(a) + 1):
        for j in range(i, len(a) + 1):
            if a[:i] + a[j:] == b:
                return True
    return False
