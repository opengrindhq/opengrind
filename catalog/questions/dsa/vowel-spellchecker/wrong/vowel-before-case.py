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
        elif shape in by_vowels:
            answer.append(by_vowels[shape])
        else:
            answer.append(by_case.get(lower, ""))
    return answer
