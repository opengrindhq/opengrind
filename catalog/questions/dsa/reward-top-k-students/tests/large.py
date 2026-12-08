"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, first):
    # A word that starts with `first`, so the three kinds of word never collide.
    return first + "".join(LETTERS[rng.int(0, 25)] for _ in range(rng.int(3, 8)))


def random_reports(rng):
    positive = [_word(rng, "p") for _ in range(N)]
    negative = [_word(rng, "n") for _ in range(N)]
    neutral = [_word(rng, "w") for _ in range(N)]
    pools = (positive, negative, neutral)
    reports = []
    for _ in range(N):
        words = []
        for _ in range(rng.int(1, 10)):
            pool = pools[rng.int(0, 2)]
            words.append(pool[rng.int(0, N - 1)])
        reports.append(" ".join(words))
    return {
        "positive_feedback": positive,
        "negative_feedback": negative,
        "report": reports,
        "student_id": rng.sample(range(1, 1_000_000_001), N),
        "k": rng.int(1, N),
    }


def equal_scores(rng):
    return {
        "positive_feedback": ["good"],
        "negative_feedback": ["bad"],
        "report": ["good"] * N,
        "student_id": rng.sample(range(1, 1_000_000_001), N),
        "k": N,
    }


def few_scores(rng):
    words = ["good", "great", "bad", "meh"]
    reports = []
    for _ in range(N):
        reports.append(" ".join(words[rng.int(0, 3)] for _ in range(rng.int(1, 3))))
    return {
        "positive_feedback": ["good", "great"],
        "negative_feedback": ["bad"],
        "report": reports,
        "student_id": rng.sample(range(1, 100_001), N),
        "k": rng.int(1, 2_000),
    }
