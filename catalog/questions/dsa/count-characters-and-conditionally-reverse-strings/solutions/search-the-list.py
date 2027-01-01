def reverse_odd_counts(words: list[str], chars: list[str]) -> list[str]:
    result = []
    for word in words:
        count = 0
        for letter in word:
            found = False
            for i in range(len(chars)):
                if chars[i] == letter:
                    found = True
                    break
            if found:
                count += 1
        result.append(word[::-1] if count % 2 == 1 else word)
    return result
