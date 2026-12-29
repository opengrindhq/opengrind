# LOW[t]: bitmask of the values whose bit t is 0. HIGH[t]: bitmask of the values whose bit t is 1.
# A set of values is a bitmask, where bit v is set when the value v is in the set.
LOW = [sum(1 << v for v in range(128) if not (v >> t) & 1) for t in range(7)]
HIGH = [sum(1 << v for v in range(128) if (v >> t) & 1) for t in range(7)]


def or_image(values: int, x: int) -> int:
    # The set {v | x : v in values}. Setting bit t moves every value with that bit clear up by 2^t.
    for t in range(7):
        if (x >> t) & 1:
            s = 1 << t
            values = (values & HIGH[t]) | ((values & LOW[t]) << s)
    return values


def xor_image(values: int, a: int) -> int:
    # The set {v ^ a : v in values}. Flipping bit t swaps the two halves of every block of size 2^t.
    for t in range(7):
        if (a >> t) & 1:
            s = 1 << t
            values = ((values & LOW[t]) << s) | ((values & HIGH[t]) >> s)
    return values


def reachable(seq: list[int], k: int) -> list[int]:
    # out[i]: the set of ORs that exactly k elements chosen from seq[:i + 1] can reach.
    reach = [0] * (k + 1)
    reach[0] = 1  # the empty choice has OR 0
    out = []
    for x in seq:
        for c in range(k, 0, -1):
            reach[c] |= or_image(reach[c - 1], x)
        out.append(reach[k])
    return out


def max_value(nums: list[int], k: int) -> int:
    n = len(nums)
    left = reachable(nums, k)
    right = reachable(nums[::-1], k)  # right[t]: the set for the last t + 1 elements
    best = 0
    sides = (0, 0)  # the ORs that the left and the right side of the cut can make
    for p in range(n - 1):  # the left half ends at p or before, the right half starts after p
        cut, sides = p + 1, (left[p], right[n - p - 2])  # cut: how many elements are left of it
        if 0 in sides:
            continue  # one side has fewer than k elements
        a_set, b_set = sides
        left_ors = [v for v in range(128) if (a_set >> v) & 1]
        for a in left_ors:
            image = xor_image(b_set, a)
            b = a ^ (image.bit_length() - 1)  # the OR on the right that gives the largest XOR with a
            value = a ^ b
            best = max(best, value)
    return best
