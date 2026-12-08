from bisect import bisect_left


def count_k_constraint_substrings(s: str, k: int, queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: both the zeros and the ones must be at most k.
    n = len(s)
    reach = [0] * n
    zeros = ones = 0
    end = -1
    for start in range(n):
        while end + 1 < n:
            nz = zeros + (s[end + 1] == "0")
            no = ones + (s[end + 1] == "1")
            if max(nz, no) > k:
                break
            zeros, ones = nz, no
            end += 1
        reach[start] = end
        if s[start] == "0":
            zeros -= 1
        else:
            ones -= 1

    prefix = [0] * (n + 1)
    for i in range(n):
        prefix[i + 1] = prefix[i] + reach[i] - i + 1

    answers = []
    for left, right in queries:
        first_full = max(left, bisect_left(reach, right))
        m = right - first_full + 1
        answers.append(prefix[first_full] - prefix[left] + m * (m + 1) // 2)
    return answers
