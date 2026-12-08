from itertools import product

ALLOWED_NEXT = {
    "a": "e",
    "e": "ai",
    "i": "aeou",
    "o": "iu",
    "u": "a",
}


def count_vowel_permutation(n: int) -> int:
    count = 0
    for word in product("aeiou", repeat=n):
        if all(word[k + 1] in ALLOWED_NEXT[word[k]] for k in range(n - 1)):
            count += 1
    return count % (10**9 + 7)
