def count_and_say(n):
    if n == 1:
        return "1"
    before = count_and_say(n - 1)
    pairs = []
    end = 0
    while end < len(before):
        # The next run starts where the last one stopped.
        start = end
        digit = before[start]
        while end < len(before) and before[end] == digit:
            end += 1
        length = end - start
        pairs.append(str(length) + digit)
    term = "".join(pairs)
    return term
