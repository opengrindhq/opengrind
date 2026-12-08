def common_chars(words: list[str]) -> list[str]:
    rest = [list(word) for word in words[1:]]
    answer = []
    for letter in words[0]:
        if all(letter in word for word in rest):
            for word in rest:
                word.remove(letter)
            answer.append(letter)
    return answer
