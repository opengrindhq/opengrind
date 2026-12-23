def count_distinct_substrings(s: str) -> int:
    root = {}
    count = 0
    for start in range(len(s)):
        node = root
        for i in range(start, len(s)):
            ch = s[i]
            child = node.get(ch)
            if child is None:
                count += 1  # a new node is a substring not seen before
                child = {}
                node[ch] = child
            node = child
    return count + 1  # the root is the empty substring
