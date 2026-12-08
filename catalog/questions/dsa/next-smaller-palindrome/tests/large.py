# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

LENGTH = 10_000


def random_even(rng):
    # 10,000 digits: a palindrome of even length with no leading zero.
    half = [str(rng.int(1, 9))] + [str(rng.int(0, 9)) for _ in range(LENGTH // 2 - 1)]
    return {'s': ''.join(half + half[::-1])}


def random_odd(rng):
    # 9,999 digits: a palindrome of odd length, with a free middle digit.
    half = [str(rng.int(1, 9))] + [str(rng.int(0, 9)) for _ in range(4999)]
    return {'s': ''.join(half + half[-2::-1])}


def one_zero_one(rng):
    # 1, then 9,998 zeros, then 1: the left half is 1 followed by zeros, so the answer gets shorter.
    return {'s': '1' + '0' * 9998 + '1'}
