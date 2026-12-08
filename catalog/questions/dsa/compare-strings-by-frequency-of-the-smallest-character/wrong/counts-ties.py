def smallest_frequency(s):
    return s.count(min(s))


def num_smaller_by_frequency(queries, words):
    counts = [smallest_frequency(w) for w in words]
    return [sum(1 for c in counts if c >= smallest_frequency(q)) for q in queries]
