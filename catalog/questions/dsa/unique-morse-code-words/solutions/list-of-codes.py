def unique_morse_representations(words: list[str]) -> int:
    morse = [".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--", "-.",
             "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--.."]
    codes = []
    for word in words:
        code = ""
        for ch in word:
            piece = morse[ord(ch) - ord("a")]
            code += piece
        at = 0
        while at < len(codes) and codes[at] != code:
            at += 1
        if at == len(codes):  # the scan reached the end, so this code is new
            codes.append(code)
    return len(codes)
