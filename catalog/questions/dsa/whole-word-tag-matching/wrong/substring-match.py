def whole_word_tags(sentence: str, tags: list[str]) -> list[str]:
    # Wrong on purpose: checks whether the tag appears anywhere, even inside a longer word.
    text = sentence.lower()
    return [tag for tag in tags if tag.lower() in text]
