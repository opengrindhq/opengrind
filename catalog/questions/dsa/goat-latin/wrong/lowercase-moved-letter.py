def to_goat_latin(sentence: str) -> str:
    # Wrong on purpose: the letter moved to the end is lowercased.
    vowels = "aeiouAEIOU"
    out = []
    for place, word in enumerate(sentence.split(" "), start=1):
        if word[0] in vowels:
            changed = word + "ma"
        else:
            changed = word[1:] + word[0].lower() + "ma"
        out.append(changed + "a" * place)
    return " ".join(out)
