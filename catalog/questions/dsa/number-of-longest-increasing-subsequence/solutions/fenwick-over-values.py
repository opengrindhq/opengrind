def count_longest_increasing(nums):
    values = sorted(set(nums))
    rank = {v: i + 1 for i, v in enumerate(values)}
    m = len(values)
    best_len = [0] * (m + 1)
    best_cnt = [0] * (m + 1)

    def query(i):
        # Best length and its count over ranks 1..i.
        length, count = 0, 0
        while i > 0:
            if best_len[i] > length:
                length, count = best_len[i], best_cnt[i]
            elif best_len[i] == length:
                count += best_cnt[i]
            i -= i & -i
        return length, count

    def update(i, length, count):
        while i <= m:
            if length > best_len[i]:
                best_len[i], best_cnt[i] = length, count
            elif length == best_len[i]:
                best_cnt[i] += count
            i += i & -i

    for x in nums:
        r = rank[x]
        prev_len, prev_cnt = query(r - 1)
        if prev_len == 0:
            update(r, 1, 1)
        else:
            update(r, prev_len + 1, prev_cnt)
    return query(m)[1]
