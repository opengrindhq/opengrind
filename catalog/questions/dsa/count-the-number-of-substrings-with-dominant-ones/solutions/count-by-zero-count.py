def number_of_substrings(s: str) -> int:
    n = len(s)
    zeros_at = [i for i, c in enumerate(s) if c == "0"]
    m = len(zeros_at)
    zeros_at.append(n)  # sentinel, so the zero after the last one is always there
    total = 0
    k = 0  # index in zeros_at of the first zero at or after the start
    for start in range(n):
        room = n - start  # characters from the start to the end of s
        for z in range(m - k + 1):
            reach = start if z == 0 else zeros_at[k + z - 1]  # first end that gives z zeros
            shortest = z + z * z  # z zeros, and the z * z ones they need
            enough = start + shortest - 1  # first end that makes it long enough
            first = max(reach, enough)
            if shortest > room:
                break  # more zeros need an even longer substring
            last = zeros_at[k + z] - 1  # the next zero ends this group
            found = max(0, last - first + 1)
            total += found
        if s[start] == "0":
            k += 1
    return total
