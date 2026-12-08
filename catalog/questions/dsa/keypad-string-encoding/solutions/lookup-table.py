def encode_keypad(s: str) -> str:
    groups = [('2', 'abc'), ('3', 'def'), ('4', 'ghi'), ('5', 'jkl'), ('6', 'mno'), ('7', 'pqrs'), ('8', 'tuv'), ('9', 'wxyz')]
    keys = {}
    for digit, letters in groups:
        for position, letter in enumerate(letters, 1):
            keys[letter] = (digit, position)
    out = []
    previous_digit = None
    for ch in s:
        if ch == ' ':
            continue
        digit, presses = keys[ch]
        if digit == previous_digit:
            out.append('#')
        out.append(digit * presses)
        previous_digit = digit
    return ''.join(out)
