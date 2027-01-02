def distinct_in_ranges(nums: list[int], ops: list[list[int]]) -> list[int]:
    upd_pos: list[int] = []
    upd_val: list[int] = []
    queries: list[tuple[int, int, int, int, int, int]] = []
    block = max(1, round(len(nums) ** (2 / 3)))
    for op in ops:
        if op[0] == 1:
            i, j = op[1], op[2]
            queries.append(((i - 1) // block, (j - 1) // block, len(upd_pos), i, j, len(queries)))
        else:
            upd_pos.append(op[1])
            upd_val.append(op[2])
    arr = [0] + nums  # positions start at 1, so slot 0 is unused
    queries.sort()  # by block of l, then block of r, then updates before
    freq = [0] * (max(nums + upd_val) + 1)
    distinct = 0
    answers = [0] * len(queries)
    left, right, done = 1, 0, 0
    for left_block, right_block, t, l, r, idx in queries:
        while done != t:
            forward = done < t
            k = done if forward else done - 1
            p = upd_pos[k]
            new_val = upd_val[k]
            old = arr[p]
            arr[p] = new_val
            upd_val[k] = old
            if left <= p <= right:
                if freq[old] == 1:
                    distinct -= 1
                freq[old] -= 1
                if freq[new_val] == 0:
                    distinct += 1
                freq[new_val] += 1
            done = k + 1 if forward else k
        while right < r:
            x = arr[right + 1]
            if freq[x] == 0:
                distinct += 1
            freq[x] += 1
            right += 1
        while left > l:
            x = arr[left - 1]
            if freq[x] == 0:
                distinct += 1
            freq[x] += 1
            left -= 1
        while right > r:
            x = arr[right]
            if freq[x] == 1:
                distinct -= 1
            freq[x] -= 1
            right -= 1
        while left < l:
            x = arr[left]
            if freq[x] == 1:
                distinct -= 1
            freq[x] -= 1
            left += 1
        answers[idx] = distinct
    return answers
