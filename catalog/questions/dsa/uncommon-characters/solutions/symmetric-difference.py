def uncommon_characters(s1: str, s2: str) -> str:
    in1 = set()
    in2 = set()
    for letter in s1:
        in1.add(letter)  # a repeat changes nothing
    for letter in s2:
        in2.add(letter)
    letters = sorted(in1 | in2)  # every letter used, once each, in alphabetical order
    result = []
    for letter in letters:
        if (letter in in1) != (letter in in2):  # in exactly one of the two sets
            result.append(letter)
    return ''.join(result)
