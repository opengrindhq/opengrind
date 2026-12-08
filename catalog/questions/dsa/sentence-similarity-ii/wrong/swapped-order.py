def are_sentences_similar(sentence1: list[str], sentence2: list[str], similar_pairs: list[list[str]]) -> bool:
    # Wrong on purpose: each word only needs a similar partner somewhere in the other sentence, not at its position.
    if len(sentence1) != len(sentence2):
        return False
    parent: dict[str, str] = {}

    def find(word: str) -> str:
        parent.setdefault(word, word)
        while parent[word] != word:
            parent[word] = parent[parent[word]]
            word = parent[word]
        return word

    for x, y in similar_pairs:
        parent[find(x)] = find(y)
    return all(any(find(a) == find(b) for b in sentence2) for a in sentence1)
