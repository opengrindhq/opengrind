from itertools import accumulate

INF = 10 ** 9


def max_removals(source: str, pattern: str, target_indices: list[int]) -> int:
    n = len(source)
    allowed = [0] * n
    for i in target_indices:
        allowed[i] = 1
    # best[k]: fewest allowed indexes used to read the first k characters of the pattern, from the source so far.
    best = [0] * (n + 1)
    for ch in pattern:
        # Reading this character at index i costs one more when i is an allowed index.
        step = [b + a if c == ch else INF for b, c, a in zip(best, source, allowed)]
        best = [INF] + list(accumulate(step, min))
    return len(target_indices) - best[n]
