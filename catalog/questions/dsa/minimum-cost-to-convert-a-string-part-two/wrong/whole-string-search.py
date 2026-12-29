from heapq import heappop, heappush


def minimum_cost(source: str, target: str, original: list[str], changed: list[str], cost: list[int]) -> int:
    # Wrong on purpose: any rule may be used anywhere, even across part of an earlier stretch.
    heap = [(0, source, 0, 0)]
    done = set()
    while heap:
        paid, text, start, stop = heappop(heap)
        if text == target:
            return paid
        if text in done:
            continue
        done.add(text)
        fits = [(at, new, price) for old, new, price in zip(original, changed, cost)
                for at in range(len(text)) if text.startswith(old, at)]
        for at, new, price in fits:
            heappush(heap, (paid + price, text[:at] + new + text[at + len(new):], at, at + len(new)))
    return -1
