def distinct_in_ranges(nums: list[int], ops: list[list[int]]) -> list[int]:
    upd_pos: list[int] = []
    upd_val: list[int] = []
    queries: list[tuple[int, int, int, int]] = []
    for op in ops:
        if op[0] == 1:
            queries.append((op[1] - 1, op[2] - 1, len(upd_pos), len(queries)))
        else:
            upd_pos.append(op[1] - 1)
            upd_val.append(op[2])
    arr = list(nums)
    block = max(1, round(len(arr) ** (2 / 3)))
    queries.sort(key=lambda q: (q[0] // block, q[1] // block, q[2]))
    freq = [0] * 1000001
    distinct = 0
    answers = [0] * len(queries)
    cl, cr, ct = 0, -1, 0
    for l, r, t, idx in queries:
        while ct != t:
            forward = ct < t
            k = ct if forward else ct - 1
            p = upd_pos[k]
            v = upd_val[k]
            if cl <= p <= cr:
                freq[arr[p]] -= 1
                if freq[arr[p]] == 0:
                    distinct -= 1
                if freq[v] == 0:
                    distinct += 1
                freq[v] += 1
            upd_val[k] = arr[p]
            arr[p] = v
            ct = k + 1 if forward else k
        while cr < r:
            cr += 1
            x = arr[cr]
            if freq[x] == 0:
                distinct += 1
            freq[x] += 1
        while cl > l:
            cl -= 1
            x = arr[cl]
            if freq[x] == 0:
                distinct += 1
            freq[x] += 1
        while cr > r:
            x = arr[cr]
            freq[x] -= 1
            if freq[x] == 0:
                distinct -= 1
            cr -= 1
        while cl < l:
            x = arr[cl]
            freq[x] -= 1
            if freq[x] == 0:
                distinct -= 1
            cl += 1
        answers[idx] = distinct
    return answers
