from collections import deque


def max_score(lengths: list[int], k: int, m: int) -> int:
    n = len(lengths)
    # The row of words start..end-1 is offset[end] - offset[start] - 1 wide.
    offset = [0] * (n + 1)
    for i, length in enumerate(lengths):
        offset[i + 1] = offset[i] + length + 1
    best = [0]  # best[i]: the best score for the first i words, the ones before word i
    loose = deque()  # starts of rows that score -1, highest best first
    snug = deque()  # starts of rows that score +1, highest best first
    first_fit, last_snug, turning = 0, -1, 0
    for end in range(1, n + 1):
        newest = end - 1  # the row that holds only its last word
        limit = offset[end] - 1 - k  # a start with a smaller offset makes the row too wide
        while offset[first_fit] < limit:
            first_fit += 1
        while last_snug + 1 <= newest and offset[last_snug + 1] <= limit + m:
            last_snug += 1

        while loose and best[loose[-1]] <= best[newest]:
            passed = loose.pop()  # no higher, and it stops being loose sooner
        loose.append(newest)
        first_loose = max(first_fit, last_snug + 1)
        while loose and loose[0] < first_loose:
            loose.popleft()

        while turning <= last_snug:
            while snug and best[snug[-1]] <= best[turning]:
                beaten = snug.pop()  # no higher, and it gets too wide sooner
            snug.append(turning)
            turning += 1
        while snug and snug[0] < first_fit:
            snug.popleft()

        from_loose = best[loose[0]] - 1 if loose else float("-inf")
        from_snug = best[snug[0]] + 1 if snug else float("-inf")
        best.append(total := max(from_loose, from_snug))
    return best[n]
