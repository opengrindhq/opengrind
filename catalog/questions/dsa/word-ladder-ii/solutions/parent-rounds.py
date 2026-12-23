ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def find_ladders(begin_word, end_word, word_list):
    words = set(word_list)
    if end_word not in words:
        return []
    parents = {}
    seen = {begin_word}
    level = [begin_word]
    while level and end_word not in parents:
        found = {}
        for word in level:
            reached = [
                candidate
                for i in range(len(word))
                for letter in ALPHABET
                for candidate in [word[:i] + letter + word[i + 1:]]
                if candidate in words and candidate not in seen
            ]
            for candidate in reached:
                found.setdefault(candidate, []).append(word)
        seen.update(found)
        parents.update(found)
        level = list(found)
    if end_word not in parents:
        return []

    chains = []

    def walk(word, tail):
        if word == begin_word:
            chains.append([begin_word] + tail)
            return
        for parent in parents[word]:
            walk(parent, [word] + tail)

    walk(end_word, [])
    return chains
