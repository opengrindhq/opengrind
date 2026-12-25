def smallest_frequency(s):
    smallest = min(s)
    count = s.count(smallest)
    return count


def num_smaller_by_frequency(queries, words):
    answer = []
    for query in queries:
        f_query = smallest_frequency(query)
        bigger_words = 0  # words whose count is strictly bigger than the query's
        for word in words:
            f_word = smallest_frequency(word)
            if f_word > f_query:
                bigger_words += 1
        answer.append(bigger_words)
    return answer
