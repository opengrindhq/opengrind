from itertools import permutations

MOD = 10**9 + 7


def count_sentence_anagrams(s):
    total = 1
    for word in s.split(" "):
        seen = set()
        for order in permutations(range(len(word))):
            spelled = "".join(word[i] for i in order)
            seen.add(spelled)
        total = total * len(seen) % MOD
    return total
