import heapq


def longest_repeating(s: str, query_characters: str, query_indices: list[int]) -> list[int]:
    n = len(s)
    BLOCK = 256
    chars = list(s)
    # starts[j] is 1 when a run starts at j; starts[n] is an end marker.
    starts = bytearray([1] + [chars[j] != chars[j - 1] for j in range(1, n)] + [1])
    # block_has_start[b] is 1 when block b holds a marker, so a search can jump over an empty block.
    blocks = n // BLOCK + 1
    block_has_start = bytearray([1 in starts[b * BLOCK:(b + 1) * BLOCK] for b in range(blocks)])
    # count[length] is how many runs have that length.
    count = [0] * (n + 1)
    begins = [j for j in range(n + 1) if starts[j]]
    for start, end in zip(begins, begins[1:]):
        count[end - start] += 1
    # heapq pops the smallest, so each length goes in behind its negative.
    heap = [(-length, length) for length in range(1, n + 1) if count[length] > 0]
    heapq.heapify(heap)

    def run_start(i):
        found = starts.rfind(1, i // BLOCK * BLOCK, i + 1)
        if found < 0:
            b = block_has_start.rfind(1, 0, i // BLOCK)
            found = starts.rfind(1, b * BLOCK, (b + 1) * BLOCK)
        return found

    def run_end(i):
        found = starts.find(1, i + 1, ((i + 1) // BLOCK + 1) * BLOCK)
        if found < 0:
            b = block_has_start.find(1, (i + 1) // BLOCK + 1)
            found = starts.find(1, b * BLOCK, (b + 1) * BLOCK)
        return found

    def set_marker(j, value):
        starts[j] = value
        b = j // BLOCK
        block_has_start[b] = 1 in starts[b * BLOCK:(b + 1) * BLOCK]

    def runs_touching(lo, hi):
        runs = []
        start = run_start(lo)
        while start <= hi:
            end = run_end(start)
            runs.append((start, end - 1, end - start))
            start = end
        return runs

    answers = []
    for i, ch in zip(query_indices, query_characters):
        old_runs = []
        new_runs = []
        if chars[i] != ch:
            lo = max(i - 1, 0)
            hi = min(i + 1, n - 1)
            old_runs = runs_touching(lo, hi)
            for _, _, length in old_runs:
                count[length] -= 1
            chars[i] = ch
            if i > 0:
                set_marker(i, chars[i] != chars[i - 1])
            if i + 1 < n:
                set_marker(i + 1, chars[i + 1] != chars[i])
            new_runs = runs_touching(lo, hi)
            for _, _, length in new_runs:
                if count[length] == 0:
                    heapq.heappush(heap, (-length, length))
                count[length] += 1
        # A length whose count fell to 0 stays in the heap until it reaches the top.
        while count[heap[0][1]] == 0:
            heapq.heappop(heap)
        longest = heap[0][1]
        answers.append(longest)
    return answers
