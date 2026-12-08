def largest_strong_pair_xor(nums: list[int]) -> int:
    values = sorted(nums)
    BITS = 20
    # A binary trie of the window's values. Node 0 is the root and a link of 0 means no child.
    # count[node] is how many window values pass through that node.
    zero, one, count = [0], [0], [0]

    def change(value: int, delta: int) -> None:
        node = 0
        for b in range(BITS - 1, -1, -1):
            links = one if (value >> b) & 1 else zero
            if links[node] == 0:
                zero.append(0)
                one.append(0)
                count.append(0)
                links[node] = len(count) - 1
            node = links[node]
            count[node] += delta

    def largest_xor_with(value: int) -> int:
        node, result = 0, 0
        for b in range(BITS - 1, -1, -1):
            bit = (value >> b) & 1
            want = zero if bit else one
            other = one if bit else zero
            nxt = want[node]
            if nxt and count[nxt] > 0:
                result |= 1 << b
                node = nxt
            else:
                node = other[node]
        return result

    best = 0
    left = 0
    for right in range(len(values)):
        y = values[right]
        change(y, 1)
        # A value x can pair with y only when 2 * x >= y. Sorted order means the window only moves forward.
        while 2 * values[left] < y:
            change(values[left], -1)
            left += 1
        best = max(best, largest_xor_with(y))
    return best
