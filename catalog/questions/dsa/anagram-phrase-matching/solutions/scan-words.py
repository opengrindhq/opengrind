MOD = 1000000007


def count_anagram_phrases(words: list[str], phrases: list[list[str]]) -> int:
    total = 0
    for phrase in phrases:
        ways = 1
        for w in phrase:
            target = sorted(w)
            ways = ways * sum(1 for x in words if sorted(x) == target) % MOD
        total = (total + ways) % MOD
    return total
