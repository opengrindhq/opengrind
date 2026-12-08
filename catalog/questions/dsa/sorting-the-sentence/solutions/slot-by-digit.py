def sort_sentence(s: str) -> str:
    words = s.split(" ")
    slots = [""] * len(words)
    for word in words:
        slots[int(word[-1]) - 1] = word[:-1]
    return " ".join(slots)
