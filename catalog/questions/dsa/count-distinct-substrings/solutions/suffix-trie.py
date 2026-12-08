def count_distinct_substrings(s: str) -> int:
    children = {}
    count = 0
    for start in range(len(s)):
        node = 0
        for ch in s[start:]:
            key = node * 26 + (ord(ch) - 97)
            child = children.get(key)
            if child is None:
                count += 1
                child = count
                children[key] = child
            node = child
    return count + 1
