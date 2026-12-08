def kth_element(a: list[int], b: list[int], k: int) -> int:
    # Wrong on purpose: throw away the front half of the array whose middle value is larger.
    while True:
        if not a:
            return b[k - 1]
        if not b:
            return a[k - 1]
        if k == 1:
            return min(a[0], b[0])
        half = k // 2
        take_a = min(half, len(a))
        take_b = min(half, len(b))
        if a[take_a - 1] > b[take_b - 1]:
            a = a[take_a:]
            k -= take_a
        else:
            b = b[take_b:]
            k -= take_b
