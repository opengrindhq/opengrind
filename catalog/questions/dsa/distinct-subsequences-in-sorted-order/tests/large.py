# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# The length limit is 12. Letters come from a small alphabet so the answer stays under 20,000 characters.


def random_word(rng):
    letters = 'ab'
    return {'s': ''.join(letters[rng.int(0, 1)] for _ in range(12))}


def repeat_pairs(rng):
    # Two letters alternating: a repeat at almost every step, at the length limit.
    return {'s': 'xy' * 6}
