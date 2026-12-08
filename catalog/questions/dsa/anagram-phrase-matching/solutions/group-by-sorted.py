MOD = 1000000007


def count_anagram_phrases(words: list[str], phrases: list[list[str]]) -> int:
    counts = {}
    for w in words:
        key = ''.join(sorted(w))
        counts[key] = counts.get(key, 0) + 1
    total = 0
    for phrase in phrases:
        ways = 1
        for w in phrase:
            ways = ways * counts.get(''.join(sorted(w)), 0) % MOD
        total = (total + ways) % MOD
    return total
