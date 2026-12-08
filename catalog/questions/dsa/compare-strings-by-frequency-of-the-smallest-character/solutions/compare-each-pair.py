def smallest_frequency(s):
    return s.count(min(s))


def num_smaller_by_frequency(queries, words):
    answer = []
    for query in queries:
        f_query = smallest_frequency(query)
        answer.append(sum(1 for w in words if smallest_frequency(w) > f_query))
    return answer
