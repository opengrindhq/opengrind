def repeated_string_match(a: str, b: str) -> int:
    for start in range(len(a)):
        matched = 0
        while matched < len(b) and b[matched] == a[(start + matched) % len(a)]:
            matched += 1
        if matched == len(b):
            copies = -(-(start + len(b)) // len(a))
            return copies
    return -1
