def random_color(rng):
    digits = '0123456789ABCDEF'
    return {'color': '#' + ''.join(digits[rng.int(0, 15)] for _ in range(6))}


def near_steps(rng):
    digits = '0123456789ABCDEF'
    out = ''
    for _ in range(3):
        v = 17 * rng.int(0, 14) + rng.int(0, 8)
        out += digits[v // 16] + digits[v % 16]
    return {'color': '#' + out}
