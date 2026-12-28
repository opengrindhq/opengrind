def substring_xor_queries(s: str, queries: list[list[int]]) -> list[list[int]]:
    longest = 30  # a value below 2^30 needs at most 30 binary digits
    found = {}  # value -> (start, end) of its shortest substring, the earliest one when lengths tie
    n = len(s)
    for start in range(n):
        value = 0
        for end in range(start, min(n, start + longest)):
            digit = int(s[end])
            doubled = value * 2
            value = doubled + digit
            length = end - start + 1
            kept = found.get(value)
            kept_length = kept[1] - kept[0] + 1 if kept else longest + 1  # none yet: longer than any
            if length < kept_length:
                found[value] = (start, end)
    answers = []
    for first, second in queries:
        target = first ^ second
        left, right = found.get(target, (-1, -1))
        answers.append([left, right])
    return answers
