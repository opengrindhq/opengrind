def str_str(haystack: str, needle: str) -> int:
    # Wrong on purpose: only the first letter is compared.
    for start in range(len(haystack) - len(needle) + 1):
        if haystack[start] == needle[0]:
            return start
    return -1
