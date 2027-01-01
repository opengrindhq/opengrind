def keypad_sequence(sentence: str) -> str:
    keys = ["abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"]
    out = []
    for ch in sentence:
        for k, letters in enumerate(keys):
            place = letters.find(ch)
            if place >= 0:
                digit = str(k + 2)
                presses = place + 1
                typed = digit * presses
                out.append(typed)
                break
    return "".join(out)
