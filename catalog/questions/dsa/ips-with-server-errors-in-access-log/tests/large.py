"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_log(rng):
    return {"lines": [f'{rng.int(1, 4)}.{rng.int(0, 3)}.0.{rng.int(1, 9)} - - [10/Oct/2023:13:55:36 +0000] "GET /x HTTP/1.1" {rng.int(200, 599)} 0' for _ in range(100000)]}


def all_errors_log(rng):
    return {"lines": [f'10.{rng.int(0, 255)}.{rng.int(0, 255)}.{rng.int(0, 255)} - - [10/Oct/2023:13:55:36 +0000] "GET /x HTTP/1.1" {rng.int(500, 599)} 0' for _ in range(100000)]}
