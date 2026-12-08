N = 100000


def large_random(rng):
    first = str(rng.int(1, 9))
    body = [str(rng.int(0, 9)) for _ in range(N - 2)]
    last = str(2 * rng.int(0, 4) + 1)
    return {"s": first + "".join(body) + last}


def large_no_answer(rng):
    # Every digit is odd, so no swap can make the number even.
    return {"s": "9" * N}


def large_zeros(rng):
    # A leading 1, a long run of zeros, and an odd last digit.
    return {"s": "1" + "0" * (N - 2) + "9"}
