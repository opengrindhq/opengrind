def decode_sequence(s: str) -> str:
    head = s[:3]
    kind = "DNA" if head == "000" else "RNA"
    table = " ACGTU"
    decoded = []
    for i in range(3, len(s), 3):
        end = i + 3
        block = s[i:end]
        number = int(block, 2)
        letter = table[number]
        decoded.append(letter)
    return kind + ": " + "".join(decoded)
