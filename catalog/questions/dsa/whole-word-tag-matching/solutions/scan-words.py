def whole_word_tags(sentence: str, tags: list[str]) -> list[str]:
    words = sentence.lower().split()
    return [tag for tag in tags if any(word == tag.lower() for word in words)]
