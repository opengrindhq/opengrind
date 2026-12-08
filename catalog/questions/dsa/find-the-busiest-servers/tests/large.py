"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000


def random_servers(rng):
    # About one request every 9,000 time units, so arrivals stay strictly increasing and under 10^9.
    k = rng.int(1, N)
    arrival = [9_000 * i + rng.int(1, 9_000) for i in range(N)]
    load = [rng.int(1, 300_000) for _ in range(N)]
    return {"k": k, "arrival": arrival, "load": load}


def one_unit_requests(rng):
    # Requests arrive every three time units and take one. The ring of 99,999 servers is free again by then,
    # so every request lands on its own preferred server, except the last one, which goes back to server 0.
    return {"k": 99_999, "arrival": [3 * i + 1 for i in range(N)], "load": [1] * N}


def every_server_busy(rng):
    # Half as many servers as requests, and every request runs past the end. The first 50,000 requests each
    # take their own server; the next 50,000 find all servers busy and are dropped.
    return {"k": 50_000, "arrival": [i + 1 for i in range(N)], "load": [1_000_000_000] * N}
