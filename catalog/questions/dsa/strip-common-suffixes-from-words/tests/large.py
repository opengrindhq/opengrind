def random_text(rng):
    letters = 'abcdefghijklmnopqrstuvwxyz'
    endings = ['ed', 'ly', 'ing', '']
    parts = []
    total = 0
    while True:
        stem = ''.join(letters[rng.int(0, 25)] for _ in range(rng.int(1, 8)))
        word = stem + endings[rng.int(0, 3)]
        extra = len(word) + (1 if parts else 0)
        if total + extra > 100000:
            break
        parts.append(word)
        total += extra
    return {'text': ' '.join(parts)}


def all_endings(rng):
    words = []
    for i in range(16000):
        ending = ['ing', 'ed', 'ly'][i % 3]
        words.append('abcdefghij'[i % 10] + ending)
    return {'text': ' '.join(words)}


def long_word(rng):
    return {'text': 'a' * 99990 + 'ing'}
