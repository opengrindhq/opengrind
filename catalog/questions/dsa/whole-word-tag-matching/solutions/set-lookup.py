def whole_word_tags(sentence: str, tags: list[str]) -> list[str]:
    words = set()
    for word in sentence.lower().split():
        words.add(word)
    result = []
    for tag in tags:
        lowered = tag.lower()
        if lowered in words:
            result.append(tag)
    return result
