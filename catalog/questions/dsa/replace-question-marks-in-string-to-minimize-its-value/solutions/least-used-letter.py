import heapq


def minimize_string_value(s: str) -> str:
    counts = [0] * 26
    for ch in s:
        if ch != "?":
            counts[ord(ch) - ord("a")] += 1
    # Heap entries are (copies so far, letter index), so ties go to the smaller letter.
    heap = [(counts[i], i) for i in range(26)]
    heapq.heapify(heap)
    chosen = []
    for ch in s:
        if ch == "?":
            copies, letter = heapq.heappop(heap)  # one more of this letter costs `copies`
            counts[letter] = copies + 1
            heapq.heappush(heap, (copies + 1, letter))
            pick = chr(ord("a") + letter)
            chosen.append(pick)
    # Sorted picks, placed in order, give the smallest string with these letter counts.
    fill = sorted(chosen)
    out = list(s)
    used = 0
    for i, ch in enumerate(s):
        if ch == "?":
            out[i] = fill[used]
            used += 1
    return "".join(out)
