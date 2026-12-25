def are_sentences_similar(sentence1: str, sentence2: str) -> bool:
    # Wrong on purpose: it only checks that the shorter words appear in order, so words may be added at many places.
    a, b = sentence1.split(" "), sentence2.split(" ")
    if len(a) > len(b):
        a, b = b, a
    matched = 0
    for word in b:
        if matched < len(a) and word == a[matched]:
            matched += 1
    return matched == len(a)
