def whole_word_tags(sentence: str, tags: list[str]) -> list[str]:
    words = set(sentence.lower().split())
    return [tag for tag in tags if tag.lower() in words]
