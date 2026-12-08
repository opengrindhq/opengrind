def spellchecker(wordlist, queries):
    def shape(word):
        return "".join("*" if c in "aeiou" else c for c in word.lower())

    answer = []
    for query in queries:
        pick = ""
        for word in wordlist:
            if word == query:
                pick = word
                break
        if pick == "":
            for word in wordlist:
                if word.lower() == query.lower():
                    pick = word
                    break
        if pick == "":
            for word in wordlist:
                if shape(word) == shape(query):
                    pick = word
                    break
        answer.append(pick)
    return answer
