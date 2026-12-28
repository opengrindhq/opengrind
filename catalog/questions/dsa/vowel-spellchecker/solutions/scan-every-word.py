def shape_of(word):
    return "".join("*" if c in "aeiou" else c for c in word.lower())


def spellchecker(wordlist, queries):
    answer = []
    for query in queries:
        pick = ""
        for i, word in enumerate(wordlist):
            if word == query:
                pick = word
                break
        if pick == "":
            for j, word in enumerate(wordlist):
                if word.lower() == query.lower():
                    pick = word
                    break
        if pick == "":
            for k, word in enumerate(wordlist):
                if shape_of(word) == shape_of(query):
                    pick = word
                    break
        answer.append(pick)
    return answer
