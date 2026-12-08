N = 100000


def random_pair(rng):
    s = ''.join([chr(rng.int(97, 122)) for _ in range(N)])
    t = ''.join([chr(rng.int(97, 122)) for _ in range(N)])
    return {'s': s, 't': t}


def all_vowels_to_consonants(rng):
    return {'s': 'a' * N, 't': 'b' * N}


def all_consonants_to_vowels(rng):
    return {'s': 'b' * N, 't': 'a' * N}
