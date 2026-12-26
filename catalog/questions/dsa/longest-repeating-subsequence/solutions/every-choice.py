def longest_repeating_subsequence(text: str) -> int:
    n = len(text)

    def best(i: int, j: int) -> int:
        # i and j are the next index each copy may use.
        if i == n or j == n:
            return 0
        skip_first = best(i + 1, j)
        skip_second = best(i, j + 1)
        take = 0
        if i != j and text[i] == text[j]:
            # The same letter at two indexes: both copies use it.
            take = 1 + best(i + 1, j + 1)
        answer = max(skip_first, skip_second, take)
        return answer

    return best(0, 0)
