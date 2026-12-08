# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
# Expected answers are computed by the build, never written here.

def big_random(rng):
    ops = ['&', '|', '^']
    parts = []
    for i in range(199):
        if i % 2 == 0:
            parts.append('T' if rng.int(0, 1) == 1 else 'F')
        else:
            parts.append(ops[rng.int(0, 2)])
    return {'exp': ''.join(parts)}

# 100 true operands joined by OR: the count is large, so the modulo matters.
def big_or(rng):
    return {'exp': '|'.join(['T'] * 100)}

# Every operator kind, shuffled, with every third operand false.
def big_mixed(rng):
    ops = ['&'] * 33 + ['|'] * 33 + ['^'] * 33
    rng.shuffle(ops)
    parts = []
    for i in range(100):
        parts.append('F' if i % 3 == 0 else 'T')
        if i < 99:
            parts.append(ops[i])
    return {'exp': ''.join(parts)}
