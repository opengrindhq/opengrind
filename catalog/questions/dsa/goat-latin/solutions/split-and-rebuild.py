def to_goat_latin(sentence: str) -> str:
    vowels = "aeiouAEIOU"
    words = sentence.split(" ")
    out = []
    for place, word in enumerate(words, start=1):
        first = word[0]
        if first in vowels:
            base = word
        else:
            base = word[1:] + first
        ending = "ma" + "a" * place
        changed = base + ending
        out.append(changed)
    return " ".join(out)
