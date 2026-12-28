def grow_match(word: str, fail: list[int], k: int, letter: str) -> int:
    # k letters of word match so far. Returns how many match once letter is read too.
    while k > 0 and letter != word[k]:
        k = fail[k - 1]
    if letter == word[k]:
        k += 1
    return k


def fail_table(word: str) -> list[int]:
    # table[i] is the length of the longest shorter prefix of word that also ends at letter i.
    m = len(word)
    table = [0] * m
    k = 0
    for i in range(1, m):
        k = grow_match(word, table, k, word[i])
        table[i] = k
    return table


def starts_of(s: str, word: str) -> list[int]:
    m = len(word)
    fail = fail_table(word)
    hits = []
    start = 0  # where the word lies: the earliest start not ruled out yet
    for i, ch in enumerate(s):
        k = grow_match(word, fail, i - start, ch)
        kept = k
        if k == m:
            hits.append(start)
            kept = fail[k - 1]  # a match can begin inside the last one
        start = i - kept + 1
    return hits


def find_all_occurrences(s: str, words: list[str]) -> list[list[int]]:
    return [starts_of(s, word) for word in words]
