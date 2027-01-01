def decode_sequence(s: str) -> str:
    head = s[:3]
    kind = "DNA" if head == "000" else "RNA"
    decoded = []
    rest = s[3:]
    while rest != "":
        block = rest[:3]
        if block == "001":
            decoded.append("A")
        elif block == "010":
            decoded.append("C")
        elif block == "011":
            decoded.append("G")
        elif block == "100":
            decoded.append("T")
        else:
            decoded.append("U")
        rest = rest[3:]
    return kind + ": " + "".join(decoded)
