def are_sentences_similar(sentence1, sentence2, similar_pairs):
    if len(sentence1) != len(sentence2):
        return False
    similar = set()
    for x, y in similar_pairs:
        similar.add((x, y))
        similar.add((y, x))
    for i in range(len(sentence1)):
        a = sentence1[i]
        b = sentence2[i]
        pair = (a, b)
        if a != b and pair not in similar:
            return False
    return True
