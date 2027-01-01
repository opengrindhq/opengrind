from bisect import bisect_left


def count_k_constraint_substrings(s: str, k: int, queries: list[list[int]]) -> list[int]:
    n = len(s)
    # reach[i] is the furthest end such that s[i..reach[i]] has at most k zeros or at most k ones.
    # Moving the start right never moves reach left, so the window only slides forward.
    reach = [0] * n
    zeros = ones = 0
    end = -1
    for start in range(n):
        while end + 1 < n:
            nz = zeros + (s[end + 1] == "0")
            no = ones + (s[end + 1] == "1")
            if min(nz, no) > k:
                break
            zeros, ones = nz, no
            end += 1
        reach[start] = end
        if s[start] == "0":
            zeros -= 1
        else:
            ones -= 1

    # Each start i contributes reach[i] - i + 1 substrings that end inside its window.
    prefix = [0] * (n + 1)
    for i in range(n):
        count = reach[i] - i + 1
        prefix[i + 1] = prefix[i] + count

    answers = []
    for left, right in queries:
        # Starts from the first one whose window reaches right onward have every end up to right valid.
        first_full = max(left, bisect_left(reach, right))
        m = right - first_full + 1
        before = prefix[first_full] - prefix[left]
        full = m * (m + 1) // 2
        answer = before + full
        answers.append(answer)
    return answers
