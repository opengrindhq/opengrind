def common_chars(words: list[str]) -> list[str]:
    rest = [list(word) for word in words[1:]]  # the copies still unused in every other word
    answer = []
    for letter in words[0]:
        if all(letter in word for word in rest):
            places = [word.index(letter) for word in rest]
            for word, place in zip(rest, places):
                word.pop(place)  # each copy pairs up only once
            answer.append(letter)
    return answer
