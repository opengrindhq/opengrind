def touching_pairs(s: str) -> list[tuple[int, int, int]]:
    ends = [0] * len(s)
    waiting = []
    for i, ch in enumerate(s):
        if ch == "1":
            waiting.append(i)
        elif waiting:
            ends[waiting.pop()] = i + 1
    return [(start, middle, ends[middle]) for start, middle in enumerate(ends)
            if 0 < middle < len(s) and ends[middle] > 0]


def make_largest_special(s: str) -> str:
    found = [s]
    seen = {s}
    for current in found:
        for start, middle, end in touching_pairs(current):
            first = current[start:middle]
            second = current[middle:end]
            swapped = current[:start] + second + first + current[end:]
            if swapped not in seen:
                seen.add(swapped)
                found.append(swapped)
    return max(found)
