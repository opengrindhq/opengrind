from collections import deque


def min_pieces(s: str, frame: int) -> int:
    n = len(s)
    INF = float("inf")
    best = [0] + [INF] * n  # best[i]: the fewest pieces that cover the first i characters
    waiting = deque()  # allowed starts still worth using, fewest pieces at the front
    latest = -1  # the latest allowed start: where the last equal pair begins
    joined = -1  # the last start that has joined the deque
    for i in range(1, n + 1):
        last = i - 1  # the piece's last character
        if last >= 1 and s[last - 1] == s[last]:
            latest = last - 1
        while joined < latest:
            joined += 1
            while waiting and best[waiting[-1]] >= best[joined]:
                beaten = waiting.pop()  # needs as many pieces or more, and goes out of reach sooner
            waiting.append(joined)
        earliest = max(0, i - frame)  # any earlier start makes the piece too long
        while waiting and waiting[0] < earliest:
            expired = waiting.popleft()  # too far back, for good
        if waiting:
            source = waiting[0]  # the front needs the fewest pieces
            best[i] = pieces = best[source] + 1
    return -1 if best[n] == INF else best[n]
