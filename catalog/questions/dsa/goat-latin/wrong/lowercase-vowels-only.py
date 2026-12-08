def to_goat_latin(sentence: str) -> str:
    # Wrong on purpose: only lowercase vowels count, so a capital vowel is treated as a consonant.
    out = []
    for place, word in enumerate(sentence.split(" "), start=1):
        if word[0] in "aeiou":
            changed = word + "ma"
        else:
            changed = word[1:] + word[0] + "ma"
        out.append(changed + "a" * place)
    return " ".join(out)
