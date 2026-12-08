def maximize_xor(nums: list[int], queries: list[list[int]]) -> list[int]:
    BITS = 30  # every value is below 2^30
    nums = sorted(nums)
    order = sorted(range(len(queries)), key=lambda i: queries[i][1])
    # Trie in flat arrays: the children of node t are at 2t (bit 0) and 2t + 1 (bit 1); 0 means no child.
    child = [0] * (2 * (len(nums) * BITS + 2))
    nodes = 1  # node 1 is the root
    answer = [-1] * len(queries)
    added = 0
    for qi in order:
        x, limit = queries[qi]
        while added < len(nums) and nums[added] <= limit:
            v = nums[added]
            added += 1
            t = 1
            for b in range(BITS - 1, -1, -1):
                k = 2 * t + ((v >> b) & 1)
                if child[k] == 0:
                    nodes += 1
                    child[k] = nodes
                t = child[k]
        if added == 0:
            continue
        t, best = 1, 0
        for b in range(BITS - 1, -1, -1):
            want = ((x >> b) & 1) ^ 1
            if child[2 * t + want]:
                best |= 1 << b
                t = child[2 * t + want]
            else:
                t = child[2 * t + (want ^ 1)]
        answer[qi] = best
    return answer
