def longest_repeating(s: str, query_characters: str, query_indices: list[int]) -> list[int]:
    # Wrong on purpose: the best length only ever grows; a run broken by an edit never lowers it.
    chars = list(s)
    n = len(chars)
    best = 1
    run = 1
    for j in range(1, n):
        run = run + 1 if chars[j] == chars[j - 1] else 1
        best = max(best, run)
    answers = []
    for i, ch in zip(query_indices, query_characters):
        chars[i] = ch
        left = i
        while left > 0 and chars[left - 1] == ch:
            left -= 1
        right = i
        while right < n - 1 and chars[right + 1] == ch:
            right += 1
        best = max(best, right - left + 1)
        answers.append(best)
    return answers
