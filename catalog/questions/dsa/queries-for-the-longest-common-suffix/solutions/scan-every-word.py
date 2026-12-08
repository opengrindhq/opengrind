def string_indices(words_container: list[str], words_query: list[str]) -> list[int]:
    answers = []
    for query in words_query:
        best_index, best_shared, best_length = -1, -1, 0
        for index, word in enumerate(words_container):
            shared = 0
            while (shared < len(word) and shared < len(query)
                   and word[-1 - shared] == query[-1 - shared]):
                shared += 1
            if shared > best_shared or (shared == best_shared and len(word) < best_length):
                best_index, best_shared, best_length = index, shared, len(word)
        answers.append(best_index)
    return answers
