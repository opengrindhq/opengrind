def unique_morse_representations(words: list[str]) -> int:
    morse = [".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--", "-.",
             "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--.."]
    seen = set()
    for word in words:
        code = ""
        for ch in word:
            piece = morse[ord(ch) - ord("a")]
            code += piece
        seen.add(code)  # a code already in the set changes nothing
    return len(seen)
