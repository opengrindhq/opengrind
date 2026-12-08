def substring_xor_queries(s: str, queries: list[list[int]]) -> list[list[int]]:
    # A value below 2^30 needs at most 30 binary digits, so only substrings up to 30 characters matter.
    found = {}  # value -> (start, end) of the shortest substring with that value, earliest start first
    n = len(s)
    for start in range(n):
        value = 0
        for end in range(start, min(n, start + 30)):
            value = value * 2 + (s[end] == "1")
            if value not in found or end - start < found[value][1] - found[value][0]:
                found[value] = (start, end)
    answers = []
    for first, second in queries:
        span = found.get(first ^ second)
        answers.append([span[0], span[1]] if span else [-1, -1])
    return answers
