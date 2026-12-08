def kth_palindrome(queries: list[int], int_length: int) -> list[int]:
    half_len = (int_length + 1) // 2
    smallest_half = 10 ** (half_len - 1)
    count = 9 * smallest_half  # every half from smallest_half up to 10^half_len - 1 gives one palindrome
    answer = []
    for k in queries:
        if k > count:
            answer.append(-1)
            continue
        s = str(smallest_half + k - 1)
        # For an odd length, leave out the middle digit when copying the half back.
        mirrored = s + s[-2::-1] if int_length % 2 else s + s[::-1]
        answer.append(int(mirrored))
    return answer
