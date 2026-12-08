import heapq

MOD = 10**9 + 7


def get_final_state(nums: list[int], k: int, multiplier: int) -> list[int]:
    n = len(nums)
    if multiplier == 1:
        return [v % MOD for v in nums]
    vals = list(nums)
    heap = [(v, i) for i, v in enumerate(vals)]
    heapq.heapify(heap)
    biggest = max(vals)
    # Multiply the smallest while the result stays at most the largest. Values never pass the largest this way.
    done = 0
    while done < k:
        v, i = heap[0]
        if v * multiplier > biggest:
            break
        heapq.heapreplace(heap, (v * multiplier, i))
        vals[i] = v * multiplier
        done += 1
    rest = k - done
    # Now the smallest times the multiplier beats every number, so the rest run in rounds. Each round
    # multiplies every number once, in the order of (value, index) seen here.
    rounds, extra = divmod(rest, n)
    order = sorted(range(n), key=lambda i: (vals[i], i))
    times = [rounds] * n
    for i in order[:extra]:
        times[i] += 1
    return [vals[i] * pow(multiplier, times[i], MOD) % MOD for i in range(n)]
