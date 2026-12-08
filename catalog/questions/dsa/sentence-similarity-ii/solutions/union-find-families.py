def are_sentences_similar(sentence1: list[str], sentence2: list[str], similar_pairs: list[list[str]]) -> bool:
    if len(sentence1) != len(sentence2):
        return False
    parent: dict[str, str] = {}

    def find(word: str) -> str:
        parent.setdefault(word, word)
        while parent[word] != word:
            parent[word] = parent[parent[word]]
            word = parent[word]
        return word

    # Joining two families keeps the chains: every word in a family is similar to every other.
    for x, y in similar_pairs:
        parent[find(x)] = find(y)
    return all(a == b or find(a) == find(b) for a, b in zip(sentence1, sentence2))
