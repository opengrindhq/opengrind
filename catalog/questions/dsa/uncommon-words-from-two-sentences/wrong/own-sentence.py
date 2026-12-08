def uncommon_from_sentences(s1, s2):
    # Wrong on purpose: a word once in its own sentence counts, even when the other sentence has it too.
    result = []
    for sentence in (s1, s2):
        words = sentence.split()
        for word in set(words):
            if words.count(word) == 1:
                result.append(word)
    return result
