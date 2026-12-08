"""Text views for the support console. The search box never reads these."""
from . import words

WORD_COLUMN = 30
BANDS = ((1, 9), (10, 99), (100, 999), (1_000, 9_999), (10_000, None))


def table(title, rows):
    """One line per (word, count) row, numbered from 1, the counts lined up on the right."""
    if not rows:
        return f"{title}: nothing to show"
    width = min(WORD_COLUMN, max(len(word) for word, _ in rows))
    lines = [f"{title}:"]
    for place, (word, count) in enumerate(rows, start=1):
        lines.append(f"{place:>3}. {words.shorten(word, WORD_COLUMN):<{width}} {count:>9}")
    return "\n".join(lines)


def bands(counts):
    """How many words fall in each band of counts, so support can see how long the tail is."""
    tally = [0] * len(BANDS)
    for count in counts:
        for i, (low, high) in enumerate(BANDS):
            if count >= low and (high is None or count <= high):
                tally[i] += 1
                break
    lines = []
    for (low, high), words_in_band in zip(BANDS, tally):
        label = f"{low}+" if high is None else f"{low}-{high}"
        lines.append(f"{label:>12} searches: {words_in_band} words")
    return "\n".join(lines)


def by_first_character(pairs):
    """Words per first character, most first, for watching where the tree grows."""
    tally = {}
    for word, _ in pairs:
        tally[word[0]] = tally.get(word[0], 0) + 1
    order = sorted(tally.items(), key=lambda item: (-item[1], item[0]))
    return "\n".join(f"{first!r}: {n}" for first, n in order)
