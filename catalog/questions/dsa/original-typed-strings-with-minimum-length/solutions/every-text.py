from itertools import groupby

MOD = 1_000_000_007


def possible_string_count(word, k):
    runs = [(letter, len(list(group))) for letter, group in groupby(word)]
    # Each run may have been typed with 1 letter, 2 letters, and so on up to all it shows.
    texts = [""]
    for letter, length in runs:
        texts = [start + letter * kept for start in texts for kept in range(1, length + 1)]
    count = 0
    for text in texts:
        letters = len(text)
        if letters >= k:
            count += 1
    return count % MOD
