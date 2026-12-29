MOD = 1000000007


def count_anagram_phrases(words: list[str], phrases: list[list[str]]) -> int:
    total = 0
    for phrase in phrases:
        ways = 1
        for w in phrase:
            target = sorted(w)
            choices = 0
            for x in words:
                if sorted(x) == target:
                    choices += 1
            ways = ways * choices % MOD
        total = (total + ways) % MOD
    return total
