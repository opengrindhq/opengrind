def are_sentences_similar(sentence1, sentence2, similar_pairs):
    if len(sentence1) != len(sentence2):
        return False
    similar = set()
    for x, y in similar_pairs:
        similar.add((x, y))
        similar.add((y, x))
    for a, b in zip(sentence1, sentence2):
        if a != b and (a, b) not in similar:
            return False
    return True
