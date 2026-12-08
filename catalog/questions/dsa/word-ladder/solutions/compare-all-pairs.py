from collections import deque


def ladder_length(begin_word, end_word, word_list):
    if end_word not in word_list:
        return 0
    words = [begin_word] + [w for w in word_list if w != begin_word]
    count = len(words)
    links = [[] for _ in range(count)]
    for i in range(count):
        for j in range(i + 1, count):
            if sum(a != b for a, b in zip(words[i], words[j])) == 1:
                links[i].append(j)
                links[j].append(i)
    target = words.index(end_word)
    steps = [0] * count
    steps[0] = 1
    queue = deque([0])
    while queue:
        at = queue.popleft()
        if at == target:
            return steps[at]
        for nxt in links[at]:
            if steps[nxt] == 0:
                steps[nxt] = steps[at] + 1
                queue.append(nxt)
    return 0
