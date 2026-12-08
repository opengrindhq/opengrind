def kth_palindrome(queries: list[int], int_length: int) -> list[int]:
    # Wrong on purpose: the whole first half is copied back, even when the length is odd.
    half_len = (int_length + 1) // 2
    smallest_half = 10 ** (half_len - 1)
    count = 9 * smallest_half
    answer = []
    for k in queries:
        if k > count:
            answer.append(-1)
        else:
            s = str(smallest_half + k - 1)
            answer.append(int(s + s[::-1]))
    return answer
