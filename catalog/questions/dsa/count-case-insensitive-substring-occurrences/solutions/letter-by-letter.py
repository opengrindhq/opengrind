def count_occurrences(parent: str, sub: str) -> int:
    m = len(sub)
    last = len(parent) - m  # the last start that leaves room for sub
    count = 0
    for start in range(last + 1):
        k = 0
        while k < m and parent[start + k].lower() == sub[k].lower():
            k += 1
        if k == m:
            count += 1
    return count
