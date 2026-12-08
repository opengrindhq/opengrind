"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The limits are the constraint maximums: 1000 rooms and 3 * 10^3 keys in total."""

N = 1000


def forward_chain(rng):
    # Room i holds the key to room i + 1, so every room is reached one step after the last.
    return {"rooms": [[i + 1] for i in range(N - 1)] + [[]]}


def backward_chain(rng):
    # Room 0 holds the key to the last room, and each room opens the one before it. The rooms are
    # reached from the back, one per pass over the list, which is slow for repeated rescans.
    return {"rooms": [[N - 1]] + [[i - 1] for i in range(1, N)]}


def random_rooms(rng):
    # Each room holds up to three distinct keys, so the total stays under 3 * 10^3.
    rooms = []
    for _ in range(N):
        k = rng.int(0, 3)
        rooms.append(rng.sample(list(range(N)), k))
    return {"rooms": rooms}
