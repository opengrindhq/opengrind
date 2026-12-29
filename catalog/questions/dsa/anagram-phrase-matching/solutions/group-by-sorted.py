MOD = 1000000007


def count_anagram_phrases(words: list[str], phrases: list[list[str]]) -> int:
    counts = {}
    for word in words:
        key = ''.join(sorted(word))
        counts[key] = counts.get(key, 0) + 1
    total = 0
    for phrase in phrases:
        ways = 1
        for w in phrase:
            wanted = ''.join(sorted(w))
            choices = counts.get(wanted, 0)
            ways = ways * choices % MOD
        total = (total + ways) % MOD
    return total
