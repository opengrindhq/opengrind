def are_sentences_similar(sentence1: list[str], sentence2: list[str], similar_pairs: list[list[str]]) -> bool:
    if len(sentence1) != len(sentence2):
        return False
    links: dict[str, list[str]] = {}
    for x, y in similar_pairs:
        links.setdefault(x, []).append(y)
        links.setdefault(y, []).append(x)
    for a, b in zip(sentence1, sentence2):
        seen = {a}  # every position starts its search again
        to_follow = [a]
        while to_follow and b not in seen:
            word = to_follow.pop()
            for near in links.get(word, []):
                if near not in seen:
                    seen.add(near)
                    to_follow.append(near)
        if b not in seen:
            return False
    return True
