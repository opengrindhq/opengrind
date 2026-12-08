MOD = 1000000007


def count_anagram_phrases(words: list[str], phrases: list[list[str]]) -> int:
    # Wrong on purpose: each group keeps only distinct words, so repeated entries count once.
    groups = {}
    for w in words:
        groups.setdefault(''.join(sorted(w)), set()).add(w)
    total = 0
    for phrase in phrases:
        ways = 1
        for w in phrase:
            ways = ways * len(groups.get(''.join(sorted(w)), set())) % MOD
        total = (total + ways) % MOD
    return total
