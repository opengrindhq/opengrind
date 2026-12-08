"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def every_second(rng):
    logs = []
    previous = -1
    for leave_time in range(1, 501):
        employee = rng.int(0, 499)
        while employee == previous:
            employee = rng.int(0, 499)
        logs.append([employee, leave_time])
        previous = employee
    return {"n": 500, "logs": logs}


def random_long(rng):
    logs = []
    previous = -1
    leave_time = 0
    for _ in range(250):
        employee = rng.int(0, 499)
        while employee == previous:
            employee = rng.int(0, 499)
        leave_time += rng.int(1, 2)
        logs.append([employee, leave_time])
        previous = employee
    return {"n": 500, "logs": logs}


def two_workers(rng):
    logs = []
    for leave_time in range(1, 501):
        logs.append([leave_time % 2, leave_time])
    return {"n": 2, "logs": logs}
