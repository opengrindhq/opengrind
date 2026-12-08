from collections import defaultdict


def kth_largest_xor_queries(kinds: list[int], xs: list[int], ks: list[int]) -> list[int]:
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
            result = (x ^ kth_largest(k)) % 1000000007
            outputs.append(result)
            add(result)
    return outputs
