def is_prefix_of_word(sentence: str, search_word: str) -> int:
    # Wrong on purpose: accepts the search word anywhere inside a word, not only at its start.
    for number, word in enumerate(sentence.split(" "), start=1):
        if search_word in word:
            return number
    return -1
