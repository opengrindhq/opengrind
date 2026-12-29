def max_substring_length(s: str, k: int) -> bool:
    if k == 0:
        return True
    n = len(s)
    first, last = {}, {}
    for i, ch in enumerate(s):
        first.setdefault(ch, i)
        last[ch] = i
    # A special piece must start at the first copy of each letter it holds, so only those starts matter.
    pieces = []  # (end, start) of the shortest special piece that begins at each such start
    for start in range(n):
        if first[s[start]] != start:
            continue
        end = last[s[start]]
        pos = start
        valid = True
        while pos <= end:
            letter = s[pos]
            pos += 1
            if first[letter] < start:  # a copy sits before the piece, so nothing special starts here
                valid = False
                break
            end = max(end, last[letter])
        if valid and not (start == 0 and end == n - 1):
            pieces.append((end, start))
    pieces.sort()
    count, last_end = 0, -1
    for end, start in pieces:
        if start > last_end:
            count += 1
            last_end = end
    return count >= k
