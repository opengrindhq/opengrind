from functools import lru_cache
from itertools import product


def pyramid_transition(bottom: str, allowed: list[str]) -> bool:
    tops = {}
    for pattern in allowed:
        tops.setdefault(pattern[:2], []).append(pattern[2])

    @lru_cache(maxsize=None)
    def can_finish(row: str) -> bool:
        if len(row) == 1:
            return True
        options = [tops.get(row[i:i + 2], []) for i in range(len(row) - 1)]
        return any(can_finish("".join(above)) for above in product(*options))

    return can_finish(bottom)
