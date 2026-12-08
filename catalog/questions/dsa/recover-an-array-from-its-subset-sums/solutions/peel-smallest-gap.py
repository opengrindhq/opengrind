from collections import Counter


def recover_array(n: int, sums: list[int]) -> list[int]:
    current = sorted(sums)
    answer = []
    for _ in range(n):
        # The smallest gap between neighbouring sums is the size of one entry.
        d = current[1] - current[0]
        counts = Counter(current)
        kept, shifted = [], []
        for s in current:
            if counts[s] == 0:
                continue
            counts[s] -= 1
            counts[s + d] -= 1
            kept.append(s)  # sums that skip the entry
            shifted.append(s + d)  # sums that include it, when the entry is -d
        if 0 in kept:
            answer.append(d)
            current = kept
        else:
            answer.append(-d)
            current = shifted
    return answer
