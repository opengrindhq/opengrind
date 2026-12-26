def smallest_frequency(s):
    smallest = min(s)
    count = s.count(smallest)
    return count


def num_smaller_by_frequency(queries, words):
    counts = [smallest_frequency(word) for word in words]
    return [sum(1 for f_word in counts if f_word >= smallest_frequency(query)) for query in queries]
