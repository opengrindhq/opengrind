"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_walk(rng):
    rooms = [str(f) + chr(65 + l) for f in range(10) for l in range(26)]
    booked = set()
    events = []
    for _ in range(N):
        room = rooms[rng.int(0, 259)]
        if room in booked:
            booked.remove(room)
            events.append('-' + room)
        else:
            booked.add(room)
            events.append('+' + room)
    return {'events': events}


def favourite_room(rng):
    rooms = [str(f) + chr(65 + l) for f in range(10) for l in range(26)]
    booked = set()
    events = []
    for _ in range(N):
        if rng.int(0, 2) == 0:
            room = '9Z'
        else:
            room = rooms[rng.int(0, 259)]
        if room in booked:
            booked.remove(room)
            events.append('-' + room)
        else:
            booked.add(room)
            events.append('+' + room)
    return {'events': events}


def cycling_rooms(rng):
    # Each room is booked and then freed, one room after another, so the log is always valid.
    rooms = [str(f) + chr(65 + l) for f in range(10) for l in range(26)]
    events = []
    for i in range(N):
        room = rooms[(i // 2) % 260]
        events.append('+' + room if i % 2 == 0 else '-' + room)
    return {'events': events}
