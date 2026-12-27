from collections import Counter


def recover_array(n: int, sums: list[int]) -> list[int]:
    current = sorted(sums)
    answer = []
    for _ in range(n):
        # The two smallest sums differ by the size of one entry.
        gap = current[1] - current[0]
        counts = Counter(current)  # copies of each sum that have no partner yet
        smaller, larger = [], []
        for s in current:
            if counts[s] == 0:
                continue  # already the partner of a smaller sum
            partner = s + gap
            counts[s] -= 1
            counts[partner] -= 1
            smaller.append(s)
            larger.append(partner)
        # The half that holds 0, the empty subset's sum, leaves the entry out.
        if 0 in smaller:
            answer.append(gap)
            current = smaller
        else:
            answer.append(-gap)
            current = larger
    return answer
