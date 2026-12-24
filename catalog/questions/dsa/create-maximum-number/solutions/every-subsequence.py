from itertools import combinations


def max_number(nums1: list[int], nums2: list[int], k: int) -> list[int]:
    def merge(a, b):
        out = []
        i = j = 0
        while i < len(a) or j < len(b):
            if a[i:] > b[j:]:
                out.append(a[i])
                i += 1
            else:
                out.append(b[j])
                j += 1
        return out

    best = []
    for take1 in range(0, min(len(nums1), k) + 1):
        take2 = k - take1
        if take2 > len(nums2):
            continue
        for pick1 in combinations(nums1, take1):
            for pick2 in combinations(nums2, take2):
                candidate = merge(pick1, pick2)
                best = max(best, candidate)
    return best
