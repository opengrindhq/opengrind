def morse_to_english(code: str) -> str:
    # Wrong on purpose: the table holds only the 26 letter codes, so digit groups are missing.
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    codes = [".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--.."]
    table = dict(zip(codes, alphabet))
    return "".join(table[group] for group in code.split())
