def are_sentences_similar(sentence1, sentence2, similar_pairs):
    # Wrong on purpose: a pair only counts in the order it was listed.
    if len(sentence1) != len(sentence2):
        return False
    similar = {(x, y) for x, y in similar_pairs}
    for a, b in zip(sentence1, sentence2):
        if a != b and (a, b) not in similar:
            return False
    return True
