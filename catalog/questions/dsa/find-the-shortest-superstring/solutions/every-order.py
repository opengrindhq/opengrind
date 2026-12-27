from itertools import permutations


def shortest_superstring(words: list[str]) -> str:
    n = len(words)

    def overlap(a: str, b: str) -> int:
        # The longest end of a that is also the start of b. A full word can't count: no word is a piece of another.
        for k in range(min(len(a), len(b)) - 1, 0, -1):
            same = a.endswith(b[:k])
            if same:
                return k
        return 0

    ov = [[overlap(words[i], words[j]) if i != j else 0 for j in range(n)] for i in range(n)]
    best = None
    for order in permutations(range(n)):
        line = [words[i] for i in order]
        shared = [ov[order[i - 1]][order[i]] for i in range(1, n)]
        text = line[0]
        for i in range(1, n):
            text += line[i][shared[i - 1]:]
        if best is None or len(text) < len(best):
            best = text
    return best
