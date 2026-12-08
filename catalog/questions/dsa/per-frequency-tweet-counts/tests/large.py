"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

NAMES = ["alpha", "beta", "gamma", "delta"]
FREQS = ["minute", "hour", "day"]


def random_calls(rng):
    calls, inputs = ["TweetCounts"], [[]]
    for _ in range(10_000):
        if rng.int(0, 1) == 0:
            calls.append("record_tweet")
            inputs.append([NAMES[rng.int(0, 3)], rng.int(0, 50_000)])
        else:
            start = rng.int(0, 50_000)
            calls.append("get_tweet_counts_per_frequency")
            inputs.append([FREQS[rng.int(0, 2)], NAMES[rng.int(0, 3)], start, start + rng.int(0, 10_000)])
    return {"calls": calls, "inputs": inputs}


def viral_burst(rng):
    calls, inputs = ["TweetCounts"], [[]]
    for _ in range(5_000):
        calls.append("record_tweet")
        inputs.append(["viral", 500_000_000 + rng.int(0, 9_999)])
    for _ in range(5_000):
        start = 500_000_000 + rng.int(0, 9_999)
        calls.append("get_tweet_counts_per_frequency")
        inputs.append(["minute", "viral", start, start + rng.int(0, 9_999)])
    return {"calls": calls, "inputs": inputs}


def far_apart(rng):
    calls, inputs = ["TweetCounts"], [[]]
    for _ in range(2_000):
        calls.append("record_tweet")
        inputs.append(["far", rng.int(0, 1_000_000_000)])
    for _ in range(4_000):
        start = rng.int(0, 999_990_000)
        calls.append("get_tweet_counts_per_frequency")
        inputs.append(["day", "far", start, start + rng.int(0, 10_000)])
    return {"calls": calls, "inputs": inputs}
