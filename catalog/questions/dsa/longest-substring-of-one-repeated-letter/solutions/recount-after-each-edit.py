def longest_repeating(s: str, query_characters: str, query_indices: list[int]) -> list[int]:
    chars = list(s)
    n = len(chars)
    answers = []
    for i, ch in zip(query_indices, query_characters):
        chars[i] = ch
        start = 0  # where the run being read began
        longest = 0
        longest_start = longest_end = 0
        for j in range(n):
            if j > 0 and chars[j] != chars[j - 1]:
                start = j
            if j - start + 1 > longest:
                longest = j - start + 1
                longest_start, longest_end = start, j
        answers.append(longest)
    return answers
