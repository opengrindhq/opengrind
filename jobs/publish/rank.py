"""The rank score: how a question orders itself for a company or for everyone. It sorts and nothing else; no screen shows it.

    score = reports + tag

reports: each sighting counts 0.5 ** (months since it / 6), so a report halves every six months, and half again if the link was vague.
tag:     6 x recency x frequency, from the tag's recency window and its frequency band.

A tag with no band weighs as a low one, so it never outranks a tag that has a band. Nothing here is a count a screen could show; the shown counts (qc.n_all and the rest) are separate.
"""
HALF_LIFE_MONTHS = 6
VAGUE = 0.5
TAG_BASE = 6.0
SCORE_PLACES = 9             # scores are rounded to this many places before anything is compared
FRESHNESS = {"30d": 1.0, "3mo": 0.8, "6mo": 0.6, "older": 0.3, "any": 0.3}
FREQUENCY = {"high": 1.0, "medium": 0.7, "low": 0.4, None: 0.4}
# A window a list asks for -> the tag windows that are fresh enough. 'any' is a list with no date of its own, so only the unlimited window takes it.
WINDOW_TAGS = {"30d": {"30d"}, "90d": {"30d", "3mo"}, "6mo": {"30d", "3mo", "6mo"}, "12mo": {"30d", "3mo", "6mo"}, "all": set(FRESHNESS)}
WINDOW_MONTHS = {"30d": 1, "90d": 3, "6mo": 6, "12mo": 12, "all": None}


def months_between(older, newer):
    return (int(newer[:4]) - int(older[:4])) * 12 + int(newer[5:]) - int(older[5:])


def month_back(month, n):
    """The month n-1 months before `month`, so that the last n months run from it to `month`."""
    year, number = int(month[:4]), int(month[5:])
    number -= n - 1
    while number <= 0:
        year, number = year - 1, number + 12
    return f"{year:04d}-{number:02d}"


def report_weight(month, now, vague=False):
    return 0.5 ** (max(months_between(month, now), 0) / HALF_LIFE_MONTHS) * (VAGUE if vague else 1.0)


def tag_points(window, band):
    return TAG_BASE * FRESHNESS[window or "any"] * FREQUENCY[band]


def score(sightings, tag, now, window="all", vague_weight=True):
    """sightings: [(month, vague)]; tag: (window, band) or None. Only what falls in `window` counts."""
    since = None if WINDOW_MONTHS[window] is None else month_back(now, WINDOW_MONTHS[window])
    total = sum(report_weight(m, now, v and vague_weight) for m, v in sightings if since is None or m >= since)
    if tag and (tag[0] or "any") in WINDOW_TAGS[window]:
        total += tag_points(*tag)
    return total
