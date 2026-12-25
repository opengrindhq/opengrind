def common_chars(words: list[str]) -> list[str]:
    def count_letters(word: str) -> list[int]:
        table = [0] * 26
        for ch in word:
            table[ord(ch) - ord("a")] += 1
        return table

    least = count_letters(words[0])  # the fewest copies of each letter in any word so far
    for word in words[1:]:
        here = count_letters(word)
        least = [min(a, b) for a, b in zip(least, here)]

    answer = []
    for i in range(26):
        letter = chr(ord("a") + i)
        for _ in range(least[i]):
            answer.append(letter)
    return answer
