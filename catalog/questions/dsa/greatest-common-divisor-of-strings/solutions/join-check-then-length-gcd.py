def gcd_of_strings(str1: str, str2: str) -> str:
    forward = str1 + str2
    backward = str2 + str1
    if forward != backward:
        return ""
    a, b = len(str1), len(str2)
    while b:
        left = a % b
        a, b = b, left
    return str1[:a]
