# Wrong on purpose: keeps only the letters of the first string that are missing from the second.
def uncommon_characters(s1: str, s2: str) -> str:
    in1 = set()
    in2 = set()
    for letter in s1:
        in1.add(letter)
    for letter in s2:
        in2.add(letter)
    letters = sorted(in1)  # the slip: a letter used only in s2 is never looked at
    result = []
    for letter in letters:
        if letter not in in2:
            result.append(letter)
    return ''.join(result)
