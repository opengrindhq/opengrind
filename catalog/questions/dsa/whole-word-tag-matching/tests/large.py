# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
ALPHA = 'abcdefghijklmnopqrstuvwxyz'


def mixed_text(rng):
    words = []
    total = 0
    while total < 100000:
        n = rng.int(1, 8)
        words.append(''.join(ALPHA[rng.int(0, 25)] for _ in range(n)))
        total += n + 1
    sentence = ' '.join(words)[:100000]
    picked = rng.sample(list(dict.fromkeys(words)), 3000)
    tags = [w.upper() if rng.int(0, 1) else w for w in picked]
    for i in range(7000):
        prefix = ''.join(ALPHA[rng.int(0, 25)] for _ in range(rng.int(5, 12)))
        x = i
        code = ''
        for _ in range(4):
            code = ALPHA[x % 26] + code
            x //= 26
        tags.append(prefix + code)
    return {'sentence': sentence, 'tags': tags}


def partial_words(rng):
    sentence = ''.join(ALPHA[rng.int(0, 25)] for _ in range(100000))
    tags = []
    for _ in range(10000):
        start = _ * 9
        tags.append(sentence[start:start + rng.int(10, 20)])
    return {'sentence': sentence, 'tags': tags}


def spaced_text(rng):
    pieces = []
    words = []
    total = 0
    while total < 100000:
        w = ''.join(ALPHA[rng.int(0, 25)] for _ in range(rng.int(1, 3)))
        gap = ' ' * rng.int(1, 10)
        words.append(w)
        pieces.append(w + gap)
        total += len(w) + len(gap)
    sentence = ''.join(pieces)[:100000]
    tags = rng.sample(list(dict.fromkeys(words)), 1500)
    for i in range(8500):
        prefix = ''.join(ALPHA[rng.int(0, 25)] for _ in range(rng.int(5, 12)))
        x = i
        code = ''
        for _ in range(4):
            code = ALPHA[x % 26] + code
            x //= 26
        tags.append(prefix + code)
    return {'sentence': sentence, 'tags': tags}
