def spellchecker(wordlist, queries):
    exact = set(wordlist)
    by_case = {}
    by_vowels = {}
    for word in wordlist:
        lower = word.lower()
        by_case.setdefault(lower, word)
        by_vowels.setdefault("".join("*" if c in "aeiou" else c for c in lower), word)
    answer = []
    for query in queries:
        lower = query.lower()
        shape = "".join("*" if c in "aeiou" else c for c in lower)
        if query in exact:
            answer.append(query)
        elif lower in by_case:
            answer.append(by_case[lower])
        else:
            answer.append(by_vowels.get(shape, ""))
    return answer
