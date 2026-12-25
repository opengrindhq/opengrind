def is_prefix_of_word(sentence: str, search_word: str) -> int:
    number = 1
    start = 0
    while start < len(sentence):
        end = sentence.find(" ", start)
        if end == -1:
            end = len(sentence)
        # The word must be long enough, and each of its first letters must agree with the search word.
        if end - start >= len(search_word) and all(
            sentence[start + k] == search_word[k] for k in range(len(search_word))
        ):
            return number
        number += 1
        start = end + 1
    return -1
