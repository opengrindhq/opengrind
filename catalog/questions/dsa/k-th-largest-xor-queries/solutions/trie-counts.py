from collections import defaultdict


def kth_largest_xor_queries(kinds: list[int], xs: list[int], ks: list[int]) -> list[int]:
    # Each value is a path of its 30 bits from node 1, highest first.
    # counts[node] is how many stored values pass through it.
    counts = defaultdict(int)

    def add(value: int) -> None:
        node = 1
        counts[node] += 1
        for bit in range(29, -1, -1):
            node = node * 2 + ((value >> bit) & 1)
            counts[node] += 1

    def kth_largest(k: int) -> int:
        node, value = 1, 0
        for _ in range(30):
            # The 1 branch: its values are all larger than those in the 0 branch.
            right = node * 2 + 1
            right_count = counts.get(right, 0)
            if right_count >= k:
                node = right
                value = value * 2 + 1
            else:
                k -= right_count
                node = right - 1
                value = value * 2
        return value

    outputs = []
    for kind, x, k in zip(kinds, xs, ks):
        if kind == 1:
            add(x)
        else:
            v = kth_largest(k)
            result = (x ^ v) % 1000000007
            outputs.append(result)
            add(result)
    return outputs
