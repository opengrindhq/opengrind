from collections import Counter


def recover_array(n: int, sums: list[int]) -> list[int]:
    # Wrong on purpose: the entry is always recorded as the positive gap, never as its negative.
    current = sorted(sums)
    answer = []
    for _ in range(n):
        d = current[1] - current[0]
        counts = Counter(current)
        kept = []
        for s in current:
            if counts[s] == 0:
                continue
            counts[s] -= 1
            counts[s + d] -= 1
            kept.append(s)
        answer.append(d)
        current = kept
    return answer
