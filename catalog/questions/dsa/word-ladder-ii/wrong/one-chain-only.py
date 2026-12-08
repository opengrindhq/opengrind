from collections import deque

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def find_ladders(begin_word, end_word, word_list):
    # Wrong on purpose: keeps only the first route that reaches each word, so one chain comes back.
    words = set(word_list)
    if end_word not in words:
        return []
    parent = {begin_word: None}
    queue = deque([begin_word])
    while queue:
        word = queue.popleft()
        if word == end_word:
            break
        for i in range(len(word)):
            for letter in ALPHABET:
                candidate = word[:i] + letter + word[i + 1:]
                if candidate in words and candidate not in parent:
                    parent[candidate] = word
                    queue.append(candidate)
    if end_word not in parent:
        return []
    chain = [end_word]
    while parent[chain[-1]] is not None:
        chain.append(parent[chain[-1]])
    return [list(reversed(chain))]
