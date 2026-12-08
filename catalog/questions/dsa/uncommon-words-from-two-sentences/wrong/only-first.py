def uncommon_from_sentences(s1, s2):
    # Wrong on purpose: only looks at the first sentence.
    words = s1.split()
    second = s2.split()
    return [word for word in set(words) if words.count(word) == 1 and word not in second]
