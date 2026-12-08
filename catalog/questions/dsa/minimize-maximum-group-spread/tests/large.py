# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 10000


def scattered_photos(rng):
    # Distinct values spread across the whole range, then shuffled.
    photos = [i * 99991 + 1 for i in range(N)]
    rng.shuffle(photos)
    return {'photos': photos, 'k': rng.int(1, 40)}


# Despite the name, these are uniform random values over the whole range, with a small minimum group size.
def clustered_photos(rng):
    photos = [rng.int(1, 1000000000) for _ in range(N)]
    return {'photos': photos, 'k': rng.int(2, 300)}


def big_group_photos(rng):
    # Random resolutions, with groups that must hold at least 5,000 photos.
    photos = [rng.int(1, 1000000000) for _ in range(N)]
    return {'photos': photos, 'k': 5000}
