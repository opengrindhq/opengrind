def is_prefix_of_word(sentence: str, search_word: str) -> int:
    # Wrong on purpose: accepts the search word at any place inside a word, not only at its start.
    words = sentence.split(" ")
    m = len(search_word)
    for number, word in enumerate(words, start=1):
        for at in range(len(word) - m + 1):
            if word[at:at + m] == search_word:
                return number
    return -1
