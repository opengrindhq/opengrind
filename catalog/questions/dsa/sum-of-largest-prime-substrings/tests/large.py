def random_digits(rng):
    choices = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9']
    return {'s': ''.join([choices[rng.int(0, 9)] for _ in range(10)])}


def prime_digits(rng):
    choices = ['1', '3', '7', '9']
    return {'s': ''.join([choices[rng.int(0, 3)] for _ in range(10)])}
