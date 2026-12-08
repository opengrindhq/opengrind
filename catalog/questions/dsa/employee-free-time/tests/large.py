"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

WORKERS = 50
BLOCKS = 50
STEP = 40_000


def busy_week(rng):
    # Random blocks with gaps and lengths of up to half a million, so no worker's blocks run past 10^8.
    schedule = []
    for _ in range(WORKERS):
        t = rng.int(0, 1_000_000)
        flat = []
        for _ in range(BLOCKS):
            start = t + rng.int(1, 500_000)
            end = start + rng.int(1, 500_000)
            flat += [start, end]
            t = end
        schedule.append(flat)
    return {"schedule": schedule}


def tiled_line(rng):
    # The whole line from 0 to 10^8 is covered by blocks that touch, so there is no gap at all.
    schedule = []
    for j in range(WORKERS):
        flat = []
        for k in range(BLOCKS):
            i = k * WORKERS + j
            flat += [i * STEP, (i + 1) * STEP]
        schedule.append(flat)
    return {"schedule": schedule}


def alternating_blocks(rng):
    # Every block takes half of its slot, so each slot leaves a gap: 2,499 gaps in all.
    schedule = []
    for j in range(WORKERS):
        flat = []
        for k in range(BLOCKS):
            i = k * WORKERS + j
            flat += [i * STEP, i * STEP + STEP // 2]
        schedule.append(flat)
    return {"schedule": schedule}
