from collections import deque


def ladder_length(begin_word, end_word, word_list):
    # Wrong on purpose: the end word counts as reachable even when it is not on the list.
    words = set(word_list) | {end_word}
    seen = {begin_word}
    queue = deque([(begin_word, 1)])
    while queue:
        word, steps = queue.popleft()
        if word == end_word:
            return steps
        for i in range(len(word)):
            for letter in "abcdefghijklmnopqrstuvwxyz":
                candidate = word[:i] + letter + word[i + 1:]
                if candidate in words and candidate not in seen:
                    seen.add(candidate)
                    queue.append((candidate, steps + 1))
    return 0
