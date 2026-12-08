def longest_repeating_subsequence(text: str) -> int:
    n = len(text)

    def best(i: int, j: int) -> int:
        # i and j are the next index each copy may use.
        if i == n or j == n:
            return 0
        answer = max(best(i + 1, j), best(i, j + 1))
        if i != j and text[i] == text[j]:
            answer = max(answer, 1 + best(i + 1, j + 1))
        return answer

    return best(0, 0)
