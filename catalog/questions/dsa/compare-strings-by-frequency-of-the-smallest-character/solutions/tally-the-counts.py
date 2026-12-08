def smallest_frequency(s):
    return s.count(min(s))


def num_smaller_by_frequency(queries, words):
    # tally[k] is how many words have exactly k copies of their smallest letter. Strings are at most 10 long.
    tally = [0] * 12
    for w in words:
        tally[smallest_frequency(w)] += 1
    # bigger[k] is how many words have a count greater than k.
    bigger = [0] * 12
    for k in range(10, -1, -1):
        bigger[k] = bigger[k + 1] + tally[k + 1]
    return [bigger[smallest_frequency(q)] for q in queries]
