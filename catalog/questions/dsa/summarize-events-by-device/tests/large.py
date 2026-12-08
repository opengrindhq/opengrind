# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100_000


def random_events(rng):
    # 50 devices, so each one gets about 2,000 events.
    ids = [f'dev{rng.int(1, 50)}' for _ in range(N)]
    stamps = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {'device_ids': ids, 'timestamps': stamps}


def many_devices(rng):
    # Every event comes from its own device, so the summary list is as long as the input.
    ids = [f'u{i}' for i in range(N)]
    rng.shuffle(ids)
    stamps = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {'device_ids': ids, 'timestamps': stamps}


def tie_heavy(rng):
    # Three devices and timestamps packed into a narrow range, so ties are common.
    names = ['red', 'green', 'blue']
    ids = [names[rng.int(0, 2)] for _ in range(N)]
    stamps = [rng.int(999_999_990, 1_000_000_000) for _ in range(N)]
    return {'device_ids': ids, 'timestamps': stamps}
