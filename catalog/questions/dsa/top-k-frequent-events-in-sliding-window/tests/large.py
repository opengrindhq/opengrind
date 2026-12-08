N = 100000

# Random gaps of 0 to 20 seconds, names from a pool of 50.
def random_stream(rng):
    times = []
    t = 0
    for _ in range(N):
        t += rng.int(0, 20)
        times.append(t)
    names = ['ev' + str(rng.int(0, 49)) for _ in range(N)]
    return {'times': times, 'names': names}

# Every event at the same second, so the whole stream is one window.
def burst_stream(rng):
    names = [['red', 'green', 'blue'][rng.int(0, 2)] for _ in range(N)]
    return {'times': [500] * N, 'names': names}

# Gaps of 55 to 65 seconds, so the window holds about one event at a time.
def sparse_stream(rng):
    times = []
    t = 0
    for _ in range(N):
        t += rng.int(55, 65)
        times.append(t)
    names = ['u' + str(rng.int(0, 999)) for _ in range(N)]
    return {'times': times, 'names': names}
