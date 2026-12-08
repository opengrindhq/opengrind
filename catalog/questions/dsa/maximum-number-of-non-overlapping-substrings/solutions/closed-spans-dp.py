import bisect


def max_num_of_substrings(s: str) -> list[str]:
    first, last = {}, {}
    for i, ch in enumerate(s):
        first.setdefault(ch, i)
        last[ch] = i
    # Each letter gives one candidate: the smallest good substring that starts at its first occurrence.
    spans = []
    for ch in first:
        left, right = first[ch], last[ch]
        j, widened = left, True
        while j <= right:
            inner = s[j]
            if first[inner] < left:
                widened = False
                break
            right = max(right, last[inner])
            j += 1
        if widened:
            spans.append((right, left))
    spans.sort()
    rights = [r for r, _ in spans]
    # best[k] holds (count, total length, chosen spans) using only the first k spans.
    best = [(0, 0, ())]
    for i, (r, l) in enumerate(spans, start=1):
        p = bisect.bisect_left(rights, l)  # spans that end before this one starts
        count, total, chosen = best[p]
        candidate = (count + 1, total + (r - l + 1), chosen + (i - 1,))
        keep = best[i - 1]
        best.append(max(keep, candidate, key=lambda t: (t[0], -t[1])))
    _, _, chosen = best[-1]
    return [s[spans[k][1]: spans[k][0] + 1] for k in chosen]
