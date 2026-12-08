def gcd_of_strings(str1: str, str2: str) -> str:
    # Wrong on purpose: takes the gcd of the lengths and returns that prefix without checking the letters.
    a, b = len(str1), len(str2)
    while b:
        a, b = b, a % b
    return str1[:a]
