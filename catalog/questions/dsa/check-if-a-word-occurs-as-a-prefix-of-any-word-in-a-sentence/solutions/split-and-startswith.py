def is_prefix_of_word(sentence: str, search_word: str) -> int:
    words = sentence.split(" ")
    for number, word in enumerate(words, start=1):
        if word.startswith(search_word):
            return number
    return -1
