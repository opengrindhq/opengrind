"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {
        "nums1": [rng.int(1, 10**9) for _ in range(N)],
        "nums2": [rng.int(1, 10**9) for _ in range(N)],
    }


def small_values(rng):
    # Only ten distinct values, so many neighbours tie and runs stay short but change often.
    return {
        "nums1": [rng.int(1, 10) for _ in range(N)],
        "nums2": [rng.int(1, 10) for _ in range(N)],
    }


def rising_rows(rng):
    # The first array climbs by more than the noise each step, so it is strictly rising and the whole
    # array is one run. The second array is noise, which only tempts a wrong answer to switch arrays.
    return {
        "nums1": [9_990 * i + rng.int(1, 9_000) for i in range(N)],
        "nums2": [rng.int(1, 10**9) for _ in range(N)],
    }
