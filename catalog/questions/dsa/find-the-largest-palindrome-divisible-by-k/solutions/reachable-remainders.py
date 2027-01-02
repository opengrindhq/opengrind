def largest_palindrome(n: int, k: int) -> str:
    full = (1 << k) - 1

    def shift(mask: int, s: int) -> int:
        # The remainders in mask, each moved up by s (mod k).
        return ((mask << s) | (mask >> (k - s))) & full

    power = [1 % k] * n
    for p in range(1, n):
        power[p] = power[p - 1] * 10 % k
    # Slot i is the pair of mirrored positions i and n - 1 - i; a digit there adds weight * digit.
    half = n // 2
    weights = []
    for i in range(half):
        mirror = n - 1 - i
        weight = (power[mirror] + power[i]) % k
        weights.append(weight)
    if n % 2:
        weight = power[half]  # the middle digit stands alone, so it counts once
        weights.append(weight)
    slots = len(weights)

    # reach[j] has bit r set when the slots from j onward can add up to remainder r (mod k).
    reach = [0] * slots + [1]
    for row in range(slots - 1, -1, -1):
        adds = [d * weights[row] % k for d in range(10)]
        mask = 0
        for add in adds:
            mask |= shift(reach[row + 1], add)
        reach[row] = mask

    # Fill the slots from the outside in, largest digit first, keeping the rest reachable.
    digits = []
    total = 0
    for j in range(slots):
        low = 1 if j == 0 else 0  # no leading zero
        for d in range(9, low - 1, -1):
            rest = (total + d * weights[j]) % k
            need = (-rest) % k  # what the later slots must add
            if (reach[j + 1] >> need) & 1:
                digits.append(d)
                total = rest
                break
    head = "".join(str(d) for d in digits[:half])
    middle = str(digits[half]) if n % 2 else ""
    return head + middle + head[::-1]
