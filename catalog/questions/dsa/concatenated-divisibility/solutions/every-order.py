from itertools import permutations


def concatenated_divisibility(nums: list[int], k: int) -> list[int]:
    # Sorted input means permutations come out in lexicographic order, so the first hit is the answer.
    for order in permutations(sorted(nums)):
        joined = int(''.join(map(str, order)))
        if joined % k == 0:
            return list(order)
    return []
