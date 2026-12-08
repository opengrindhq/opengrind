def count_and_say(n):
    # Wrong on purpose: the count is never reset to 1 when a new run starts.
    term = "1"
    for _ in range(n - 1):
        out = []
        count = 0
        for i in range(len(term)):
            count += 1
            if i + 1 == len(term) or term[i + 1] != term[i]:
                out.append(str(count) + term[i])
        term = "".join(out)
    return term
