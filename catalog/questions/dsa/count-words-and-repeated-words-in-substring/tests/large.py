# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_words(rng):
    vocab = ['ab', 'cd', 'efg', 'h', 'ij', 'kl', 'mno']
    parts = []
    total = 0
    while total < N:
        w = vocab[rng.int(0, 6)]
        parts.append(w)
        total += len(w) + 1
    text = ' '.join(parts)[:N]
    start = rng.int(0, 500)
    end = len(text) - rng.int(0, 500)
    return {'text': text, 'start': start, 'end': end}


def full_repeat(rng):
    # The same word over and over, just under the length limit.
    text = ('ab ' * 33333)[:-1]
    return {'text': text, 'start': 0, 'end': len(text)}


def distinct_words(rng):
    # Every 3-letter word once, plus 2,000 repeats, in shuffled order.
    alphabet = 'abcdefghijklmnopqrstuvwxyz'
    words = []
    for i in range(26 * 26 * 26):
        words.append(alphabet[i // 676] + alphabet[(i // 26) % 26] + alphabet[i % 26])
    words.extend(rng.sample(words, 2000))
    rng.shuffle(words)
    text = ' '.join(words)
    return {'text': text, 'start': 0, 'end': len(text)}
