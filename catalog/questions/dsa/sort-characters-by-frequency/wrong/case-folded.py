from collections import Counter


def frequency_sort(s: str) -> str:
    # Wrong on purpose: lowercases first, so an uppercase letter and its lowercase form count as one character.
    counts = Counter(s.lower())
    return "".join(ch * k for ch, k in sorted(counts.items(), key=lambda item: -item[1]))
