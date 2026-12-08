N = 100_000


def random_log(rng):
    levels = ['INFO', 'WARN', 'ERROR']
    messages = ['Disk full', 'Cache miss', 'Timeout reached', 'Bad gateway', 'Queue overflow']
    lines = []
    for i in range(N):
        level = levels[rng.int(0, 2)]
        message = messages[rng.int(0, 4)]
        lines.append(f't{i:06d} {level}: {message}')
    return {'lines': lines}


def distinct_errors(rng):
    # Every ERROR message is different, so every count is 1.
    codes = list(range(N))
    rng.shuffle(codes)
    return {'lines': [f't{i:06d} ERROR: Fault code {code}' for i, code in enumerate(codes)]}


def mixed_levels(rng):
    lines = []
    for i in range(N):
        n = rng.int(1, 50)
        if rng.int(0, 2) == 0:
            lines.append(f't{i:06d} ERROR: Retry {n} failed')
        else:
            lines.append(f't{i:06d} INFO: Retry {n} ok')
    return {'lines': lines}
