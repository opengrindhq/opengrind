def common_chars(words: list[str]) -> list[str]:
    def count_letters(word: str) -> list[int]:
        table = [0] * 26
        for ch in word:
            table[ord(ch) - ord("a")] += 1
        return table

    least = count_letters(words[0])
    for word in words[1:]:
        least = [min(a, b) for a, b in zip(least, count_letters(word))]

    answer = []
    for i, times in enumerate(least):
        answer.extend([chr(ord("a") + i)] * times)
    return answer
