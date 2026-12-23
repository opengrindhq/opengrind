def count_longest_increasing(nums):
    values = sorted(set(nums))
    rank = {v: i + 1 for i, v in enumerate(values)}
    m = len(values)
    # Block i covers the last (i & -i) of the ranks 1..i. It keeps the longest length there, and its ways.
    best_len = [0] * (m + 1)
    best_cnt = [0] * (m + 1)

    def query(i):
        # The longest length over ranks 1..i, and its ways.
        length, count = 0, 0
        while i > 0:
            if best_len[i] > length:
                length, count = best_len[i], best_cnt[i]
            elif best_len[i] == length:
                count += best_cnt[i]
            i -= i & -i
        return length, count

    def update(i, length, count):
        # Tell every block that covers rank i.
        while i <= m:
            if length > best_len[i]:
                best_len[i], best_cnt[i] = length, count
            elif length == best_len[i]:
                best_cnt[i] += count
            i += i & -i

    for x in nums:
        r = rank[x]
        prev_len, prev_cnt = query(r - 1)  # smaller values only
        new_len = 1 if prev_len == 0 else prev_len + 1
        new_cnt = 1 if prev_len == 0 else prev_cnt
        update(r, new_len, new_cnt)
    return query(m)[1]
