"""Generators for the large tests, at the limit of 2 * 10^4 method calls. Each takes the harness's seeded `rng` and returns
the call sequence as {"calls": [...], "inputs": [...]}. The expected outputs are computed by the build, never written here."""

LIMIT = 20_000
STATIONS = ["Stn" + str(i) for i in range(12)]


def busy_day(rng):
    # Riders tap in and out at random stations, with average queries mixed in, so many pairs get long histories.
    calls = ["UndergroundSystem"]
    inputs = [[]]
    inside = []  # riders currently tapped in, as a list so one can be picked at random
    where = {}  # rider -> (station, time of tap-in)
    pairs = []  # (start, end) of every finished trip, repeats included
    t = 1
    while len(calls) <= LIMIT:
        t += rng.int(1, 2)
        roll = rng.int(0, 9)
        if roll < 3 or not inside:
            rider = rng.int(1, 1_000_000)
            if rider in where:
                continue
            station = STATIONS[rng.int(0, len(STATIONS) - 1)]
            where[rider] = (station, t)
            inside.append(rider)
            calls.append("check_in")
            inputs.append([rider, station, t])
        elif roll < 6 or not pairs:
            i = rng.int(0, len(inside) - 1)
            rider = inside[i]
            inside[i] = inside[-1]
            inside.pop()
            start, _ = where.pop(rider)
            end = STATIONS[rng.int(0, len(STATIONS) - 1)]
            pairs.append((start, end))
            calls.append("check_out")
            inputs.append([rider, end, t])
        else:
            start, end = pairs[rng.int(0, len(pairs) - 1)]
            calls.append("get_average_time")
            inputs.append([start, end])
    return {"calls": calls, "inputs": inputs}


def one_pair(rng):
    # Nine thousand riders all make the same Stn0 to Stn1 trip, then the average is asked for a thousand times.
    calls = ["UndergroundSystem"]
    inputs = [[]]
    t = 1
    for _ in range(9_000):
        rider = rng.int(1, 1_000_000)
        duration = rng.int(1, 50)
        calls += ["check_in", "check_out"]
        inputs += [[rider, "Stn0", t], [rider, "Stn1", t + duration]]
        t += duration + 1
    for _ in range(1_000):
        calls.append("get_average_time")
        inputs.append(["Stn0", "Stn1"])
    return {"calls": calls, "inputs": inputs}


def limits(rng):
    # Riders with ids near the top of the range, tapping in and out at times that climb toward 10^6.
    calls = ["UndergroundSystem"]
    inputs = [[]]
    t = 980_000
    for _ in range(9_900):
        rider = rng.int(900_000, 1_000_000)
        calls += ["check_in", "check_out"]
        inputs += [[rider, "Stn2", t], [rider, "Stn3", t + 1]]
        t += 2
    for _ in range(200):
        calls.append("get_average_time")
        inputs.append(["Stn2", "Stn3"])
    return {"calls": calls, "inputs": inputs}
