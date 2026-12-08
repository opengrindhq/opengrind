# Generators for the large tests. Each takes the seeded rng and returns calls and inputs.
# The first call always builds an empty ExamTracker. Method calls stay at most 100,000 in total.

N = 50_000


def busy_session(rng):
    # All records first, then all queries.
    calls = ['ExamTracker']
    inputs = [[]]
    t = 0
    for _ in range(N):
        t += rng.int(1, 10_000)
        calls.append('record')
        inputs.append([t, rng.int(0, 100)])
    for _ in range(N):
        a = rng.int(0, t)
        b = rng.int(a, t)
        calls.append('total_score')
        inputs.append([a, b])
    return {'calls': calls, 'inputs': inputs}


def alternating_session(rng):
    # A record, then a query, repeated.
    calls = ['ExamTracker']
    inputs = [[]]
    t = 0
    for _ in range(N):
        t += rng.int(1, 10_000)
        calls.append('record')
        inputs.append([t, rng.int(0, 100)])
        a = rng.int(0, t)
        b = rng.int(a, t)
        calls.append('total_score')
        inputs.append([a, b])
    return {'calls': calls, 'inputs': inputs}


def edge_session(rng):
    # Times reach the limit 10^9 with every score at the maximum.
    calls = ['ExamTracker']
    inputs = [[]]
    for i in range(1, N + 1):
        calls.append('record')
        inputs.append([i * 20_000, 100])
    for _ in range(N):
        a = rng.int(0, 1_000_000_000)
        b = rng.int(a, 1_000_000_000)
        calls.append('total_score')
        inputs.append([a, b])
    return {'calls': calls, 'inputs': inputs}
