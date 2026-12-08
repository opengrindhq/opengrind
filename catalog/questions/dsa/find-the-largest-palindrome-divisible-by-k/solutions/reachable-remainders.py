def largest_palindrome(n: int, k: int) -> str:
    full = (1 << k) - 1

    def shift(mask: int, s: int) -> int:
        # The remainders in mask, each moved up by s (mod k).
        return ((mask << s) | (mask >> (k - s))) & full

    power = [1 % k] * n
    for p in range(1, n):
        power[p] = power[p - 1] * 10 % k
    # Slot i is the pair of mirrored positions i and n - 1 - i; a digit there adds weight * digit.
    weights = [(power[n - 1 - i] + power[i]) % k for i in range(n // 2)]
    if n % 2:
        weights.append(power[n // 2])  # the middle digit
    slots = len(weights)

    # reach[j] has bit r set when the slots from j onward can add up to remainder r (mod k).
    reach = [0] * (slots + 1)
    reach[slots] = 1
    for j in range(slots - 1, -1, -1):
        mask = 0
        for d in range(10):
            mask |= shift(reach[j + 1], d * weights[j] % k)
        reach[j] = mask

    # Fill the slots from the outside in, largest digit first, keeping the rest reachable.
    digits = []
    total = 0
    for j in range(slots):
        low = 1 if j == 0 else 0  # no leading zero
        for d in range(9, low - 1, -1):
            rest = (total + d * weights[j]) % k
            if (reach[j + 1] >> ((-rest) % k)) & 1:
                digits.append(d)
                total = rest
                break
    half = n // 2
    head = "".join(str(d) for d in digits[:half])
    middle = str(digits[half]) if n % 2 else ""
    return head + middle + head[::-1]
