def first_letter_frequency(s):
    return s.count(s[0])


def num_smaller_by_frequency(queries, words):
    tally = [0] * 12
    for word in words:
        tally[first_letter_frequency(word)] += 1
    bigger = [0] * 12
    for k in range(10, -1, -1):
        above = k + 1
        bigger[k] = bigger[above] + tally[above]
    return [bigger[first_letter_frequency(query)] for query in queries]
