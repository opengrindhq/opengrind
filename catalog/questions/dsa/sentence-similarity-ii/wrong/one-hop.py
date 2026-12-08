def are_sentences_similar(sentence1: list[str], sentence2: list[str], similar_pairs: list[list[str]]) -> bool:
    # Wrong on purpose: only a pair named directly counts, so chains of pairs are never followed.
    if len(sentence1) != len(sentence2):
        return False
    direct = set()
    for x, y in similar_pairs:
        direct.add((x, y))
        direct.add((y, x))
    return all(a == b or (a, b) in direct for a, b in zip(sentence1, sentence2))
