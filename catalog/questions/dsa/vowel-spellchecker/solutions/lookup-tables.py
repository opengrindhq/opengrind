def shape_of(lower):
    return "".join("*" if c in "aeiou" else c for c in lower)


def spellchecker(wordlist, queries):
    exact = set(wordlist)
    by_case = {}
    by_vowels = {}
    for word in wordlist:
        lower = word.lower()
        shape = shape_of(lower)
        if lower not in by_case:
            by_case[lower] = word
        if shape not in by_vowels:
            by_vowels[shape] = word
    answer = []
    for query in queries:
        query_lower = query.lower()
        query_shape = shape_of(query_lower)
        if query in exact:
            pick = query
        elif query_lower in by_case:
            pick = by_case[query_lower]
        else:
            pick = by_vowels.get(query_shape, "")
        answer.append(pick)
    return answer
