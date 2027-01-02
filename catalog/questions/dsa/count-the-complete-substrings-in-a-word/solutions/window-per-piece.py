def count_complete_substrings(word: str, k: int) -> int:
    n = len(word)
    total = 0
    start = 0
    for end in range(1, n + 1):
        if end < n:
            gap = abs(ord(word[end]) - ord(word[end - 1]))
            if gap <= 2:
                continue
        # word[start:end] is one piece: no neighbours in it are more than two apart.
        distinct = len({word[i] for i in range(start, end)})
        length = end - start
        for m in range(1, min(distinct, length // k) + 1):
            # A window of m * k letters is complete when m letters appear exactly k times each.
            size = m * k
            count = [0] * 26
            good = 0  # letters that appear exactly k times in the window
            left = start
            last = start + size - 1  # the window is full once right gets here
            for right in range(start, end):
                joins = ord(word[right]) - ord("a")
                count[joins] += 1
                if count[joins] == k:
                    good += 1
                elif count[joins] == k + 1:
                    good -= 1
                if right > last:
                    leaves = ord(word[left]) - ord("a")
                    if count[leaves] == k:
                        good -= 1
                    elif count[leaves] == k + 1:
                        good += 1
                    count[leaves] -= 1
                    left += 1
                if right >= last and good == m:
                    total += 1
        start = end
    return total
