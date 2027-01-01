def find_valid_pair(s: str) -> str:
    for i in range(len(s) - 1):
        pair = s[i:i + 2]
        a, b = int(pair[0]), int(pair[1])
        count_a = count_b = 0
        for c in s:  # read the whole string again for this pair
            digit = int(c)
            if digit == a:
                count_a += 1
            if digit == b:
                count_b += 1
        if a != b and count_a == a and count_b == b:
            return pair
    return ""
