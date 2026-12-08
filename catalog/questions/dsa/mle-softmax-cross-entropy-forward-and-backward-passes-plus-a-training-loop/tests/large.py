"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_batch(rng):
    features = [[rng.int(-100, 100) / 10.0 for _ in range(10)] for _ in range(500)]
    labels = [rng.int(0, 9) for _ in range(500)]
    return {'features': features, 'labels': labels, 'classes': 10, 'steps': 30, 'rate': 0.1}


def structured_batch(rng):
    # Deterministic rows, so the batch is the same on every run; labels cycle through all ten classes.
    features = [[((i * (k + 3)) % 101) / 10.0 for k in range(10)] for i in range(500)]
    labels = [(i * 7) % 10 for i in range(500)]
    return {'features': features, 'labels': labels, 'classes': 10, 'steps': 30, 'rate': 0.1}


def full_batch(rng):
    # Every feature at the limit and every label 0: the largest scores the limits allow.
    return {'features': [[1000.0] * 10 for _ in range(500)], 'labels': [0] * 500, 'classes': 10, 'steps': 30, 'rate': 0.1}
