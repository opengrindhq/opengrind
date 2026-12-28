from itertools import product


def pyramid_transition(bottom: str, allowed: list[str]) -> bool:
    tops = {}  # pair -> the blocks that can sit on it
    for pattern in allowed:
        tops.setdefault(pattern[:2], []).append(pattern[2])
    memo = {}  # row -> can it be built up to a single block?

    def can_finish(row: str) -> bool:
        if len(row) == 1:
            return True
        if row in memo:
            return memo[row]
        pairs = [row[i:i + 2] for i in range(len(row) - 1)]
        options = [tops.get(pair, []) for pair in pairs]
        result = False
        for blocks in product(*options):  # one block for each pair, in every combination
            above = "".join(blocks)
            if can_finish(above):
                result = True
                break
        memo[row] = result
        return result

    return can_finish(bottom)
