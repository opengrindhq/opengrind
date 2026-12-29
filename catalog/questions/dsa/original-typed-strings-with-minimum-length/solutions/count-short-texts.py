from itertools import groupby

MOD = 1_000_000_007


def possible_string_count(word, k):
    runs = [len(list(group)) for _, group in groupby(word)]
    total = 1
    for length in runs:
        total = total * length % MOD
    r = len(runs)
    # Every run keeps at least one letter, so with k or more runs no text is too short.
    if r >= k:
        return total

    # The r first letters are always there. A text is short when it has fewer than `need` extra letters.
    need = k - r
    # ways[j] is how many texts of the runs so far have j extra letters.
    empty = [1] + [0] * (need - 1)
    ways = empty
    for run in range(r):
        length = runs[run]
        old = ways
        # running[i] is the sum of the first i counts of the old row.
        running = [0] * (need + 1)
        for i in range(need):
            running[i + 1] = running[i] + old[i]
        ways = [0] * need
        # This run adds 0 to `most` extra letters, so the text before it had from `low` to j.
        most = length - 1
        for j in range(need):
            low = max(0, j - most)
            whole = running[j + 1]
            cut = running[low]
            ways[j] = (whole - cut) % MOD
    short = sum(ways) % MOD
    return (total - short) % MOD
