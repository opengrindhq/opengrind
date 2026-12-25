from itertools import product


def count_vowel_permutation(n: int) -> int:
    MOD = 10**9 + 7
    vowels = "aeiou"
    allowed_next = {"a": "e", "e": "ai", "i": "aeou", "o": "iu", "u": "a"}
    count = 0
    for first in vowels:
        for rest in product(vowels, repeat=n - 1):
            word = (first,) + rest
            if all(word[k + 1] in allowed_next[word[k]] for k in range(n - 1)):
                count += 1
    total = count % MOD
    return total
