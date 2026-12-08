from collections import deque


def odd_even_jumps(arr: list[int]) -> int:
    n = len(arr)

    def next_index(i: int, odd: bool):
        # Look at every later index and keep the best destination for this kind of jump.
        best = None
        for j in range(i + 1, n):
            if odd:
                if arr[j] >= arr[i] and (best is None or arr[j] < arr[best]):
                    best = j
            elif arr[j] <= arr[i] and (best is None or arr[j] > arr[best]):
                best = j
        return best

    good = 0
    for start in range(n):
        # A state is (index, whether the next jump is odd).
        seen = {(start, True)}
        queue = deque([(start, True)])
        reached = False
        while queue:
            i, odd = queue.popleft()
            if i == n - 1:
                reached = True
                break
            j = next_index(i, odd)
            if j is not None and (j, not odd) not in seen:
                seen.add((j, not odd))
                queue.append((j, not odd))
        good += reached
    return good
