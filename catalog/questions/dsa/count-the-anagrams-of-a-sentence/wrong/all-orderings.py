MOD = 10**9 + 7


def count_sentence_anagrams(s):
    # Wrong on purpose: every ordering of each word counts, even when two orderings give the same word.
    total = 1
    for word in s.split(" "):
        ways = 1
        for i in range(2, len(word) + 1):
            ways = ways * i % MOD
        total = total * ways % MOD
    return total
