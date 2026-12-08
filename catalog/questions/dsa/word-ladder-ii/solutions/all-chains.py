ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def find_ladders(begin_word, end_word, word_list):
    words = set(word_list)
    if end_word not in words:
        return []
    chains = []
    chain = [begin_word]
    on_chain = {begin_word}

    def extend(word):
        if word == end_word:
            chains.append(list(chain))
            return
        for i in range(len(word)):
            for letter in ALPHABET:
                candidate = word[:i] + letter + word[i + 1:]
                if candidate in words and candidate not in on_chain:
                    on_chain.add(candidate)
                    chain.append(candidate)
                    extend(candidate)
                    chain.pop()
                    on_chain.remove(candidate)

    extend(begin_word)
    if not chains:
        return []
    shortest = min(len(found) for found in chains)
    return [found for found in chains if len(found) == shortest]
