def find_occurrences(text: str, first: str, second: str) -> list[str]:
    words = text.split(" ")
    result = []
    for i in range(len(words) - 1):
        if words[i] == first and words[i + 1] == second:
            result.append(words[i + 2])
    return result
