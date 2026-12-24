def count_and_say(n):
    term = "1"
    for number in range(2, n + 1):
        before = term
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
