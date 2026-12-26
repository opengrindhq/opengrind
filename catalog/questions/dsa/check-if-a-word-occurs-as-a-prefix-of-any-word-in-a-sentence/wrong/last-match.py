def is_prefix_of_word(sentence: str, search_word: str) -> int:
    # Wrong on purpose: keeps overwriting the answer, so the last word that begins with the search word wins.
    words = sentence.split(" ")
    answer = -1
    for number, word in enumerate(words, start=1):
        if word.startswith(search_word):
            answer = number
    return answer
