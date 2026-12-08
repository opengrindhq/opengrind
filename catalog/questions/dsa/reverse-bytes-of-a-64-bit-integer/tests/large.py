# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# x is passed as its decimal digits.


def random_u64(rng):
    # Two random 32-bit halves make a full-width 64-bit value.
    return {"x": str((rng.int(0, 2**32 - 1) << 32) | rng.int(0, 2**32 - 1))}


def top_bit_set(rng):
    # The top bit is always set, so the answer's lowest byte is at least 128.
    return {"x": str((1 << 63) | rng.int(0, 2**63 - 1))}
