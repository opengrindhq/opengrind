def keypad_sequence(sentence: str) -> str:
    table = {}
    for k, letters in enumerate(["abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"]):
        for place, letter in enumerate(letters):
            table[letter] = str(k + 2) * (place + 1)
    return "".join(table[letter] for letter in sentence)
