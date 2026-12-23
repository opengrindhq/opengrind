from bisect import bisect_left


def max_num_of_substrings(s: str) -> list[str]:
    first, last = {}, {}
    for i, ch in enumerate(s):
        first.setdefault(ch, i)
        last[ch] = i
    # Each letter gives at most one candidate: the smallest good substring that starts at its first occurrence.
    spans = []  # (right, left)
    for ch in first:
        left, right = first[ch], last[ch]
        j, closed = left, True
        while j <= right:
            inner = s[j]
            j += 1
            if first[inner] < left:  # a copy sits before the span, so nothing good starts here
                closed = False
                break
            right = max(right, last[inner])
        if closed:
            spans.append((right, left))
    spans.sort()
    rights = [right for right, _ in spans]
    # Entry k uses only the first k spans: the best count, its total length and the spans it chose.
    count, total, chosen = [0], [0], [()]
    for i, (right, left) in enumerate(spans, start=1):
        fits = bisect_left(rights, left)  # how many spans end before this one starts
        length = right - left + 1
        cand_count = count[fits] + 1
        cand_total = total[fits] + length
        if cand_count > count[i - 1] or (cand_count == count[i - 1] and cand_total < total[i - 1]):
            count.append(cand_count)
            total.append(cand_total)
            chosen.append(chosen[fits] + (i - 1,))
        else:
            count.append(count[i - 1])
            total.append(total[i - 1])
            chosen.append(chosen[i - 1])
    return [s[spans[k][1]: spans[k][0] + 1] for k in chosen[-1]]
