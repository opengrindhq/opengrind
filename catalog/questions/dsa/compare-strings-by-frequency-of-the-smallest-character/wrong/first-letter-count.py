def first_letter_frequency(s):
    return s.count(s[0])


def num_smaller_by_frequency(queries, words):
    tally = [0] * 12
    for w in words:
        tally[first_letter_frequency(w)] += 1
    bigger = [0] * 12
    for k in range(10, -1, -1):
        bigger[k] = bigger[k + 1] + tally[k + 1]
    return [bigger[first_letter_frequency(q)] for q in queries]
