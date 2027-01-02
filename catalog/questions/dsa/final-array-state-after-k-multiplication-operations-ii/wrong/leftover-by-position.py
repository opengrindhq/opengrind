import heapq

MOD = 10**9 + 7


def get_final_state(nums: list[int], k: int, multiplier: int) -> list[int]:
    # Wrong on purpose: the steps left over after the whole rounds go to the first positions of the array, not to
    # the smallest numbers.
    n = len(nums)
    if multiplier == 1:
        return [v % MOD for v in nums]
    vals = list(nums)
    heap = [(v, i) for i, v in enumerate(vals)]
    heapq.heapify(heap)
    biggest = max(vals)
    done = 0
    while done < k and heap[0][0] * multiplier <= biggest:
        v, i = heap[0]
        vals[i] = v * multiplier
        heapq.heapreplace(heap, (vals[i], i))
        done += 1
    rounds, extra = divmod(k - done, n)
    times = [rounds + 1 if i < extra else rounds for i in range(n)]
    return [vals[i] * pow(multiplier, times[i], MOD) % MOD for i in range(n)]
