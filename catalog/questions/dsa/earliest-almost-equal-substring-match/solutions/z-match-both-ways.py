def z_function(line: str) -> list[int]:
    size = len(line)
    z = [0] * size
    left = right = 0  # the box: the match found so far that reaches furthest right
    for i in range(1, size):
        known = 0
        if i < right:
            twin = i - left  # the same place in the front of line
            room = right - i  # letters left in the box
            known = min(room, z[twin])
        z[i] = known
        while i + z[i] < size and line[z[i]] == line[i + z[i]]:
            z[i] += 1
        if i + z[i] > right:
            left, right = i, i + z[i]
    return z


def min_starting_index(s: str, pattern: str) -> int:
    n, m = len(s), len(pattern)
    fronts = z_function(pattern + "#" + s)
    backs = z_function(pattern[::-1] + "#" + s[::-1])
    need = m - 1  # all the letters but one
    for start in range(n - m + 1):
        end = start + m - 1
        mirror = m + 1 + (n - 1 - end)  # where s[end] sits in the reversed line
        front = fronts[m + 1 + start]  # letters that agree, reading from the left
        back = backs[mirror]  # letters that agree, reading from the right
        agree = front + back
        if agree >= need:
            return start
    return -1
