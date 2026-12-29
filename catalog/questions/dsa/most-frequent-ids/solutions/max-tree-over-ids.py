from collections import defaultdict


def most_frequent_i_ds(nums, freq):
    size = 1 << 17  # IDs go up to 10^5, so 2^17 boxes are enough
    best = defaultdict(int)  # best[size + id] is that ID's count; every other place holds the larger of the two it joins
    count = defaultdict(int)
    answer = []
    for x, f in zip(nums, freq):
        count[x] += f
        copies = count[x]
        node = size + x
        best[node] = copies
        node //= 2
        while node:
            best[node] = max(best[2 * node], best[2 * node + 1])
            node //= 2
        top = best[1]
        answer.append(top)
    return answer
