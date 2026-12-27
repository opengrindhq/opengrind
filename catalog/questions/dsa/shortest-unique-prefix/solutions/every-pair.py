def shortest_unique_prefix(words: list[str]) -> list[str]:
    n = len(words)
    result = []
    for i in range(n):
        word = words[i]
        shared = [0] * n
        for j in range(n):
            if j != i:
                shared[j] = shared_length(word, words[j])
        longest = max(shared)
        result.append(word[:longest + 1])
    return result


def shared_length(a: str, b: str) -> int:
    length = 0
    while length < len(a) and length < len(b) and a[length] == b[length]:
        length += 1
    return length
