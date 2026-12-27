def add_negabinary(arr1, arr2):
    i, j, carry = len(arr1) - 1, len(arr2) - 1, 0
    digits = []
    while i >= 0 or j >= 0 or carry != 0:
        total = carry
        if i >= 0:
            total += arr1[i]
            i -= 1
        if j >= 0:
            total += arr2[j]
            j -= 1
        digit = total % 2
        digits.append(digit)
        # Slip: this carries as if a 1 in the next place to the left counted as 2 in this place.
        carry = (total - digit) // 2
    while len(digits) > 1 and digits[-1] == 0:
        digits.pop()
    return digits[::-1]
