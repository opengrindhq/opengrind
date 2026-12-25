def smallest_frequency(s):
    smallest = min(s)
    count = s.count(smallest)
    return count


def num_smaller_by_frequency(queries, words):
    # tally[k] is how many words have count k. Strings are at most 10 long; slot 11 stays 0.
    tally = [0] * 12
    for word in words:
        f_word = smallest_frequency(word)
        tally[f_word] += 1
    # bigger[k] is how many words have a count greater than k.
    bigger = [0] * 12
    for k in range(10, -1, -1):
        above = k + 1
        bigger[k] = bigger[above] + tally[above]
    answer = []
    for query in queries:
        f_query = smallest_frequency(query)
        answer.append(bigger[f_query])
    return answer
