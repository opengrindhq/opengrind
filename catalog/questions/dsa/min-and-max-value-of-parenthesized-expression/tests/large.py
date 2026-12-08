# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

def random_expr(rng):
    digits = [rng.int(0, 9) for _ in range(16)]
    ops = ['+' if rng.int(0, 1) == 0 else '*' for _ in range(15)]
    parts = []
    for i in range(15):
        parts.append(str(digits[i]))
        parts.append(ops[i])
    parts.append(str(digits[15]))
    return {"exp": ''.join(parts)}


def nines_mix(rng):
    ops = ['+' if rng.int(0, 1) == 0 else '*' for _ in range(15)]
    parts = []
    for i in range(15):
        parts.append('9')
        parts.append(ops[i])
    parts.append('9')
    return {"exp": ''.join(parts)}


def zero_nine_mix(rng):
    digits = [str(rng.int(0, 1) * 9) for _ in range(16)]
    ops = ['+' if rng.int(0, 1) == 0 else '*' for _ in range(15)]
    parts = []
    for i in range(15):
        parts.append(digits[i])
        parts.append(ops[i])
    parts.append(digits[15])
    return {"exp": ''.join(parts)}
