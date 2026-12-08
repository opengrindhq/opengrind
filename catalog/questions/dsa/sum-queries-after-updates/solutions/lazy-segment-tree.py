def handle_query(nums1: list[int], nums2: list[int], queries: list[list[int]]) -> list[int]:
    n = len(nums1)
    # ones[node]: how many 1s the node's stretch holds. flip[node]: its children still owe it a flip.
    ones = [0] * (4 * n)
    flip = [False] * (4 * n)

    def build(node: int, lo: int, hi: int) -> None:
        if lo == hi:
            ones[node] = nums1[lo]
            return
        mid = (lo + hi) // 2
        build(2 * node, lo, mid)
        build(2 * node + 1, mid + 1, hi)
        ones[node] = ones[2 * node] + ones[2 * node + 1]

    def apply(node: int, lo: int, hi: int) -> None:
        ones[node] = hi - lo + 1 - ones[node]
        flip[node] = not flip[node]

    def update(node: int, lo: int, hi: int, left: int, right: int) -> None:
        if right < lo or hi < left:
            return
        if left <= lo and hi <= right:
            apply(node, lo, hi)
            return
        mid = (lo + hi) // 2
        if flip[node]:
            apply(2 * node, lo, mid)
            apply(2 * node + 1, mid + 1, hi)
            flip[node] = False
        update(2 * node, lo, mid, left, right)
        update(2 * node + 1, mid + 1, hi, left, right)
        ones[node] = ones[2 * node] + ones[2 * node + 1]

    build(1, 0, n - 1)
    total = sum(nums2)
    answers = []
    for kind, a, b in queries:
        if kind == 1:
            update(1, 0, n - 1, a, b)
        elif kind == 2:
            total += a * ones[1]
        else:
            answers.append(total)
    return answers
