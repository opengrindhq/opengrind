def largest_palindrome(n: int, k: int) -> str:
    # Wrong on purpose: every pair takes its largest digit, then only the innermost slot is changed to fix the remainder.
    power = [pow(10, p, k) for p in range(n)]
    weights = [(power[n - 1 - i] + power[i]) % k for i in range(n // 2)]
    if n % 2:
        weights.append(power[n // 2])
    digits = [9] * len(weights)
    total = sum(d * w for d, w in zip(digits, weights)) % k
    last = len(weights) - 1
    for d in range(9, (1 if last == 0 else 0) - 1, -1):
        if (total - digits[last] * weights[last] + d * weights[last]) % k == 0:
            digits[last] = d
            break
    else:
        return ""
    half = n // 2
    head = "".join(str(d) for d in digits[:half])
    middle = str(digits[half]) if n % 2 else ""
    return head + middle + head[::-1]
