def find_all_concatenated_words_in_a_dict(words):
    by_length = sorted(words, key=len)
    shorter = set()
    result = []
    for w in by_length:
        reach = [True]  # reach[i]: the first i letters split into words already in the set
        for end in range(1, len(w) + 1):
            found = False
            for start in range(end):
                piece = w[start:end]
                if reach[start] and piece in shorter:
                    found = True
                    break
            reach.append(found)
        if reach[len(w)]:
            result.append(w)
        shorter.add(w)  # only now, so w is never its own piece
    return result
