def mirror(half: int, int_length: int) -> int:
    front = str(half)
    back = front[::-1]
    if int_length % 2:
        back = back[1:]  # an odd length has one middle digit, and front already holds it
    whole = front + back
    return int(whole)


def kth_palindrome(queries: list[int], int_length: int) -> list[int]:
    half_len = (int_length + 1) // 2
    smallest_half = 10 ** (half_len - 1)
    count = 9 * smallest_half  # one palindrome for each half from smallest_half up
    answer = []
    for k in queries:
        if k > count:
            answer.append(-1)
        else:
            half = smallest_half + k - 1
            palindrome = mirror(half, int_length)
            answer.append(palindrome)
    return answer
