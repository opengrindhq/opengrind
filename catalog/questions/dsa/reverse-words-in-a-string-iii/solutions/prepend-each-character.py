def reverse_words(s):
    words = []
    for word in s.split(" "):
        reversed_word = ""
        for ch in word:
            reversed_word = ch + reversed_word
        words.append(reversed_word)
    return " ".join(words)
