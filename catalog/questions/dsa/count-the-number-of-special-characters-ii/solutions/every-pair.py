def number_of_special_chars(word: str) -> int:
    smalls, capitals = [], []
    for i, ch in enumerate(word):
        if ch.islower():
            smalls.append(i)
        else:
            capitals.append(i)
    paired, broken = set(), set()
    for small in smalls:
        letter = word[small]
        for capital in capitals:
            gap = 0  # stays 0 when the two are different letters
            if word[capital].lower() == letter:
                gap = capital - small
                paired.add(letter)
            if gap < 0:
                broken.add(letter)
    return len(paired) - len(broken)
