def whole_word_tags(sentence: str, tags: list[str]) -> list[str]:
    # Wrong on purpose: keeps a tag found anywhere in the sentence, even inside a longer word.
    text = sentence.lower()
    result = []
    for tag in tags:
        lowered = tag.lower()
        at = text.find(lowered)
        if at >= 0:
            result.append(tag)
    return result
