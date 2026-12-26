def are_sentences_similar(sentence1: list[str], sentence2: list[str], similar_pairs: list[list[str]]) -> bool:
    if len(sentence1) != len(sentence2):
        return False
    parent: dict[str, str] = {}

    def find(word: str) -> str:
        parent.setdefault(word, word)  # a new word is a family of its own
        while parent[word] != word:
            parent[word] = parent[parent[word]]  # halve the path as we go
            word = parent[word]
        return word

    for x, y in similar_pairs:
        root_x, root_y = find(x), find(y)
        parent[root_x] = root_y
    for a, b in zip(sentence1, sentence2):
        if a == b:
            continue
        root_a, root_b = find(a), find(b)
        if root_a != root_b:
            return False
    return True
