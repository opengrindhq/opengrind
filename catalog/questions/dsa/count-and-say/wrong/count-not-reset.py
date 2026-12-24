def count_and_say(n):
    # Wrong on purpose: the count is never set back when a new run starts.
    term = "1"
    for number in range(2, n + 1):
        before = term
        pairs = []
        count = 0
        for index in range(len(before)):
            digit = before[index]
            count += 1
            run_ends = index + 1 == len(before) or before[index + 1] != digit
            if run_ends:
                pairs.append(str(count) + digit)
        term = "".join(pairs)
    return term
