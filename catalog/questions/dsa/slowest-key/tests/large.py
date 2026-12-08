N = 1000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def large_random(rng):
    times = []
    cur = 0
    for _ in range(N):
        cur += rng.int(1, 999999)
        times.append(cur)
    keys = "".join(LETTERS[rng.int(0, 25)] for _ in range(N))
    return {"release_times": times, "keys_pressed": keys}


def large_all_equal_durations(rng):
    times = [1000 * (i + 1) for i in range(N)]
    keys = "".join(LETTERS[rng.int(0, 25)] for _ in range(N))
    return {"release_times": times, "keys_pressed": keys}


def large_increasing(rng):
    times = []
    cur = 0
    for i in range(N):
        cur += i + 1
        times.append(cur)
    keys = "".join(LETTERS[rng.int(0, 25)] for _ in range(N))
    return {"release_times": times, "keys_pressed": keys}
