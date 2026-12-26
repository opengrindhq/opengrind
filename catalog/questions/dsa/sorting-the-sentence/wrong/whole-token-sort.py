def sort_sentence(s: str) -> str:
    words = s.split(" ")
    # Wrong on purpose: the words are sorted as text, so the letters decide the order before the digits do.
    ordered = sorted(words)
    answer = []
    for i in range(len(ordered)):
        word = ordered[i]
        letters = word[:-1]
        answer.append(letters)
    return " ".join(answer)
