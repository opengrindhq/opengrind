N = 100_000


def large_yes(rng):
    # Every value of arr2 is a copy taken from arr1, so the answer is true.
    arr1 = [rng.int(0, 1_000_000_000) for _ in range(N)]
    arr2 = rng.sample(arr1, N)
    return {"arr1": arr1, "arr2": arr2}


def large_no(rng):
    # One value is 1,000,000,000, which arr1 never holds, so the answer is false.
    arr1 = [rng.int(0, 999_999_999) for _ in range(N)]
    arr2 = rng.sample(arr1, N - 1) + [1_000_000_000]
    return {"arr1": arr1, "arr2": arr2}


def large_dup(rng):
    # Small value range, so most values repeat many times in both arrays.
    arr1 = [rng.int(0, 1000) for _ in range(N)]
    arr2 = [rng.int(0, 1000) for _ in range(N)]
    return {"arr1": arr1, "arr2": arr2}
