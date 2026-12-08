# Generators for the random tests. Each takes the harness's seeded rng and returns the arguments by name.


def _clock(rng, suffix):
    hour = rng.int(1, 12)
    if rng.int(0, 3) == 0:
        return f'{hour}{suffix}'
    return f'{hour}:{rng.int(0, 59):02d}{suffix}'


def random_pair(rng):
    first = _clock(rng, ['am', 'pm'][rng.int(0, 1)])
    second = _clock(rng, ['am', 'pm'][rng.int(0, 1)])
    return {'first': first, 'second': second}


def random_pair_pm(rng):
    return {'first': _clock(rng, 'pm'), 'second': _clock(rng, 'am')}


def random_am_pair(rng):
    return {'first': _clock(rng, 'am'), 'second': _clock(rng, 'am')}
