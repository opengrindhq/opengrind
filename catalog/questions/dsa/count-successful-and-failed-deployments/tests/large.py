N = 100_000
SUCCESS = '{"status": "success"}'
FAILED = '{"status": "failed"}'
BROKEN = ['not json', '{"status": "oops"}', '{"status": "success", "id": "7"}', '', '{"state": "failed"}']


def random_batch(rng):
    entries = []
    for _ in range(N):
        pick = rng.int(0, 9)
        if pick < 4:
            entries.append(SUCCESS)
        elif pick < 8:
            entries.append(FAILED)
        else:
            entries.append(BROKEN[rng.int(0, len(BROKEN) - 1)])
    return {'entries': entries}


def all_success_batch(rng):
    # Every entry is a valid success record, the largest count the first answer can take.
    return {'entries': [SUCCESS] * N}


def failed_heavy_batch(rng):
    # Failures everywhere except one bad entry at a random position.
    entries = [FAILED] * N
    entries[rng.int(0, N - 1)] = 'not json'
    return {'entries': entries}
