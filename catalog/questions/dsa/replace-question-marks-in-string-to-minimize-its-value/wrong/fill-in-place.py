import heapq


def minimize_string_value(s: str) -> str:
    # Wrong on purpose: writes each picked letter straight into place and never sorts the picks.
    counts = [0] * 26
    for ch in s:
        if ch != "?":
            counts[ord(ch) - ord("a")] += 1
    heap = [(counts[i], i) for i in range(26)]
    heapq.heapify(heap)
    out = []
    for ch in s:
        if ch == "?":
            copies, letter = heapq.heappop(heap)
            out.append(chr(ord("a") + letter))
            heapq.heappush(heap, (copies + 1, letter))
        else:
            out.append(ch)
    return "".join(out)
