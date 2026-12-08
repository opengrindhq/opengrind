def is_prefix_of_word(sentence: str, search_word: str) -> int:
    # Wrong on purpose: keeps overwriting the answer, so the last matching word wins.
    answer = -1
    for number, word in enumerate(sentence.split(" "), start=1):
        if word.startswith(search_word):
            answer = number
    return answer
