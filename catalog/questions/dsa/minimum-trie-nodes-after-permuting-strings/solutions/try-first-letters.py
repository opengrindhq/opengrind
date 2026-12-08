from functools import lru_cache
from itertools import product


def min_trie_nodes(words: list[str]) -> int:
    @lru_cache(maxsize=None)
    def best(state: tuple[str, ...]) -> int:
        # Each entry is the sorted letters a word still has to place below this node.
        if not state:
            return 0
        result = None
        for picks in product(*[sorted(set(w)) for w in state]):
            groups: dict[str, list[str]] = {}
            for w, c in zip(state, picks):
                members = groups.setdefault(c, [])
                rest = w.replace(c, '', 1)
                if rest:
                    members.append(rest)
            total = sum(1 + best(tuple(sorted(m))) for m in groups.values())
            if result is None or total < result:
                result = total
        return result

    return 1 + best(tuple(sorted(''.join(sorted(w)) for w in words)))
