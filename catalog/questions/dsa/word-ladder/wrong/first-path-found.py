def ladder_length(begin_word, end_word, word_list):
    # Wrong on purpose: depth-first search that returns the first chain it reaches the end word by.
    seen = {begin_word}

    def search(word, steps):
        if word == end_word:
            return steps
        for other in word_list:
            if other not in seen and sum(a != b for a, b in zip(word, other)) == 1:
                seen.add(other)
                found = search(other, steps + 1)
                if found:
                    return found
        return 0

    return search(begin_word, 1)
