def sort_sentence(s: str) -> str:
    words = s.split(" ")
    ordered = sorted(words, key=lambda word: word[-1])
    answer = []
    for i in range(len(ordered)):
        word = ordered[i]
        letters = word[:-1]
        answer.append(letters)
    return " ".join(answer)
