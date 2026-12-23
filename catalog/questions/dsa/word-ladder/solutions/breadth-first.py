from collections import deque


def ladder_length(begin_word, end_word, word_list):
    unvisited = set(word_list)
    if end_word not in unvisited:
        return 0
    unvisited.discard(begin_word)
    queue = deque([(begin_word, 1)])
    while queue:
        word, steps = queue.popleft()
        if word == end_word:
            return steps
        for i in range(len(word)):
            tries = [word[:i] + letter + word[i + 1:] for letter in "abcdefghijklmnopqrstuvwxyz"]
            for candidate in [made for made in tries if made in unvisited]:
                unvisited.remove(candidate)
                queue.append((candidate, steps + 1))
    return 0
