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
            copies, letter = heapq.heappop(heap)
            chosen.append(chr(ord("a") + letter))
            heapq.heappush(heap, (copies + 1, letter))
    # Sorted picks, placed in order, give the smallest string with these letter counts.
    chosen.sort()
    fill = iter(chosen)
    return "".join(next(fill) if ch == "?" else ch for ch in s)
