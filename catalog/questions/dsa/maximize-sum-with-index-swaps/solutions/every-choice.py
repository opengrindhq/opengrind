import sys


def max_sum(arr1: list[int], arr2: list[int]) -> int:
    # The recursion goes one call deep per index; raise the limit if needed, never lower it.
    n = len(arr1)
    sys.setrecursionlimit(max(sys.getrecursionlimit(), n + 100))
    swapped = [0] * n

    def best_from(i):
        # Best score once indices 0 to i - 1 are decided.
        if i == n:
            top = [arr2[k] if swapped[k] else arr1[k] for k in range(n)]
            bottom = [arr1[k] if swapped[k] else arr2[k] for k in range(n)]
            gaps = 0  # inside each index
            links = 0  # from each index to the next
            for k in range(n):
                gaps += abs(top[k] - bottom[k])
                if k > 0:
                    links += abs(top[k] - bottom[k - 1])
            score = gaps + links
            return score
        swapped[i] = 0
        if_kept = best_from(i + 1)
        swapped[i] = 1
        if_swapped = best_from(i + 1)
        return max(if_kept, if_swapped)

    return best_from(0)
