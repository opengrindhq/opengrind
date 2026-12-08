def shortest_matching_substring(s, p):
    first, middle, last = p.split("*")
    start = s.find(first)
    if start == -1:
        return -1
    mid = s.find(middle, start + len(first))
    if mid == -1:
        return -1
    end = s.find(last, mid + len(middle))
    if end == -1:
        return -1
    return end + len(last) - start
