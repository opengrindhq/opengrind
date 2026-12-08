def unique_morse_representations(words: list[str]) -> int:
    morse = [".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--", "-.",
             "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--.."]
    codes = []
    for word in words:
        code = "".join(morse[ord(ch) - ord("a")] for ch in word)
        if code not in codes:
            codes.append(code)
    return len(codes)
