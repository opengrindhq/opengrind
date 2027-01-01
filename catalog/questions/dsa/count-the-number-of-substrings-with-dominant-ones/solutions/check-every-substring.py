def number_of_substrings(s: str) -> int:
    n = len(s)
    total = 0
    for start in range(n):
        zeros = 0
        ones = 0
        for end in range(start, n):
            if s[end] == "0":
                zeros += 1
            else:
                ones += 1
            need = zeros * zeros
            if ones >= need:
                total += 1
    return total
