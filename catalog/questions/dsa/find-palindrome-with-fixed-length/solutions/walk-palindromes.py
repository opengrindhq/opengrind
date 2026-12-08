def kth_palindrome(queries: list[int], int_length: int) -> list[int]:
    half_len = (int_length + 1) // 2
    answer = []
    for k in queries:
        found = -1
        seen = 0
        # Walk every palindrome of this length from the smallest, and stop at the k-th.
        for half in range(10 ** (half_len - 1), 10 ** half_len):
            s = str(half)
            p = s + s[::-1] if int_length % 2 == 0 else s + s[-2::-1]
            seen += 1
            if seen == k:
                found = int(p)
                break
        answer.append(found)
    return answer
