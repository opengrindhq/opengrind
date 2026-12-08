def to_goat_latin(sentence: str) -> str:
    vowels = "aeiouAEIOU"
    out = []
    for place, word in enumerate(sentence.split(" "), start=1):
        if word[0] in vowels:
            changed = word + "ma"
        else:
            changed = word[1:] + word[0] + "ma"
        out.append(changed + "a" * place)
    return " ".join(out)
