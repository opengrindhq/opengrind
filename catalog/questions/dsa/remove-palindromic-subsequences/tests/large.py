def large_palindrome(rng):
    half = "".join("a" if rng.int(0, 1) == 0 else "b" for _ in range(500))
    return {"s": half + half[::-1]}


def large_non_palindrome(rng):
    half = "".join("a" if rng.int(0, 1) == 0 else "b" for _ in range(499))
    return {"s": "a" + half + "b" * 500}


def large_alternating(rng):
    return {"s": "ab" * 500}
