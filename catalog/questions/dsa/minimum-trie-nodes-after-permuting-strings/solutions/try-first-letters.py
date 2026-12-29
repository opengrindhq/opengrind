from itertools import product


def min_trie_nodes(words: list[str]) -> int:
    memo: dict[str, int] = {}

    def best(state: str) -> int:
        # The fewest nodes below one node. state holds the letters each word still has
        # to place there: every word's letters in order, the words in order, one space apart.
        if state in memo:
            return memo[state]
        left = state.split()
        for picks in product(*[sorted(set(w)) for w in left]):
            groups: dict[str, list[str]] = {}
            for w, c in zip(left, picks):
                groups.setdefault(c, []).append(w.replace(c, '', 1))
            # One node for each group, and under it the best its leftovers can do.
            under = {letter: ' '.join(sorted(filter(None, rest))) for letter, rest in groups.items()}
            below = {letter: best(under[letter]) if under[letter] else 0 for letter in groups}
            total = len(groups) + sum(below.values())
            kept = memo.get(state, total)
            memo[state] = fewest = min(kept, total)
        return memo[state]

    return 1 + best(' '.join(sorted(''.join(sorted(w)) for w in words)))
