def substring_xor_queries(s: str, queries: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: a later substring of the same length replaces the stored one, so ties keep the last start.
    found = {}
    n = len(s)
    for start in range(n):
        value = 0
        for end in range(start, min(n, start + 30)):
            value = value * 2 + (s[end] == "1")
            if value not in found or end - start <= found[value][1] - found[value][0]:
                found[value] = (start, end)
    answers = []
    for first, second in queries:
        span = found.get(first ^ second)
        answers.append([span[0], span[1]] if span else [-1, -1])
    return answers
