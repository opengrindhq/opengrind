from itertools import permutations


def concatenated_divisibility(nums: list[int], k: int) -> list[int]:
    # Sorted input means permutations come out from smallest to largest, so the first hit is the answer.
    for order in permutations(sorted(nums)):
        # The remainder after each number has been joined on.
        rems = []
        rem = 0
        for x in order:
            rem = (rem * 10 ** len(str(x)) + x) % k
            rems.append(rem)
        if rem == 0:
            return list(order)
    return []
