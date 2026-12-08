"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _seat_for(students, n):
    # Where the next student sits: the best gap, found by scanning them all.
    if not students:
        return 0
    best, p = -1, -1
    if students[0] > 0:
        best, p = students[0], 0
    for i in range(len(students) - 1):
        a, b = students[i], students[i + 1]
        if b - a >= 2 and (b - a) // 2 > best:
            best, p = (b - a) // 2, a + (b - a) // 2
    if students[-1] < n - 1 and n - 1 - students[-1] > best:
        p = n - 1
    return p


def _put(students, p):
    i = 0
    while i < len(students) and students[i] < p:
        i += 1
    students.insert(i, p)


def _run(rng, n, seat_percent, calls_total):
    calls, inputs, students = ["ExamRoom"], [[n]], []
    for _ in range(calls_total):
        if students and (len(students) == n or rng.int(1, 100) > seat_percent):
            p = students[rng.int(0, len(students) - 1)]
            students.remove(p)
            calls.append("leave")
            inputs.append([p])
        else:
            p = _seat_for(students, n)
            _put(students, p)
            calls.append("seat")
            inputs.append([])
    return {"calls": calls, "inputs": inputs}


def busy_room(rng):
    # A huge row where students come and go, so the room is never full.
    return _run(rng, 10 ** 9, 55, 10000)


def churn_room(rng):
    # The same mix at an even pace: few students at once, many gaps split and merged.
    return _run(rng, 10 ** 9, 50, 10000)


def packed_room(rng):
    # A small row that fills up, so leaves are needed to make room.
    return _run(rng, 600, 70, 10000)
