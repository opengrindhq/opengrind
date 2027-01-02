def whole_word_tags(sentence: str, tags: list[str]) -> list[str]:
    words = sentence.lower().split()
    result = []
    for tag in tags:
        lowered = tag.lower()
        for i in range(len(words)):
            if words[i] == lowered:
                result.append(tag)
                break
    return result
