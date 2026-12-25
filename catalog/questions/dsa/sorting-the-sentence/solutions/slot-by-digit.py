def sort_sentence(s: str) -> str:
    words = s.split(" ")
    slots = [""] * len(words)
    for i in range(len(words)):
        word = words[i]
        digit = int(word[-1])
        position = digit - 1  # digits count from 1, slots from 0
        letters = word[:-1]
        slots[position] = letters
    return " ".join(slots)
