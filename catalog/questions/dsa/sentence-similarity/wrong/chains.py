def are_sentences_similar(sentence1, sentence2, similar_pairs):
    # Wrong on purpose: follows chains of pairs, so similarity becomes transitive.
    if len(sentence1) != len(sentence2):
        return False
    parent = {}

    def find(word):
        parent.setdefault(word, word)
        while parent[word] != word:
            word = parent[word]
        return word

    for x, y in similar_pairs:
        parent[find(x)] = find(y)
    for a, b in zip(sentence1, sentence2):
        if a != b and find(a) != find(b):
            return False
    return True
