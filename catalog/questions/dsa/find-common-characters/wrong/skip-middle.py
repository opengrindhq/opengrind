def common_chars(words: list[str]) -> list[str]:
    # Wrong on purpose: only the first and the last word are compared.
    if len(words) == 1:
        return list(words[0])
    last = list(words[-1])
    answer = []
    for letter in words[0]:
        if letter in last:
            last.remove(letter)
            answer.append(letter)
    return answer
