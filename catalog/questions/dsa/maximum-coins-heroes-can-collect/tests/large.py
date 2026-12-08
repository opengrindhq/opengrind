N = 100_000


def random_mix(rng):
    heroes = [rng.int(0, 10**9) for _ in range(N)]
    monsters = [rng.int(0, 10**9) for _ in range(N)]
    coins = [rng.int(0, 1000) for _ in range(N)]
    return {"heroes": heroes, "monsters": monsters, "coins": coins}


def same_power(rng):
    return {"heroes": [10**9] * N, "monsters": [10**9] * N, "coins": [1000] * N}


def rising_monsters(rng):
    monsters = [i * 10_000 for i in range(N)]
    coins = [rng.int(0, 1000) for _ in range(N)]
    heroes = [rng.int(0, 10**9) for _ in range(N)]
    return {"heroes": heroes, "monsters": monsters, "coins": coins}
