def keypad_sequence(sentence: str) -> str:
    keys = ["abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"]
    table = {}
    for k, letters in enumerate(keys):
        digit = str(k + 2)
        for place, letter in enumerate(letters):
            presses = place + 1
            table[letter] = digit * presses
    out = []
    for ch in sentence:
        typed = table[ch]
        out.append(typed)
    return "".join(out)
