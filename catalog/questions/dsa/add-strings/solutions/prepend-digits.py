def add_strings(num1: str, num2: str) -> str:
    i, j, carry = len(num1) - 1, len(num2) - 1, 0
    result = ""
    while i >= 0 or j >= 0 or carry:
        total = carry
        if i >= 0:
            total += ord(num1[i]) - ord("0")
            i -= 1
        if j >= 0:
            total += ord(num2[j]) - ord("0")
            j -= 1
        # Adding to the front copies the answer each time, which is what makes this quadratic.
        result = chr(ord("0") + total % 10) + result
        carry = total // 10
    return result
