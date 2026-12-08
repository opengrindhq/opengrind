def unique_morse_representations(words: list[str]) -> int:
    morse = [".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..", ".---", "-.-", ".-..", "--", "-.",
             "---", ".--.", "--.-", ".-.", "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--.."]
    seen = set()
    for word in words:
        seen.add("".join(morse[ord(ch) - ord("a")] for ch in word))
    return len(seen)
