def morse_to_english(code: str) -> str:
    alphabet = "abcdefghijklmnopqrstuvwxyz0123456789"
    codes = [".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--..", "-----", ".----", "..---", "...--", "....-", ".....", "-....", "--...", "---..", "----."]
    table = dict(zip(codes, alphabet))
    return "".join(table[group] for group in code.split())
