def xor_queries(arr: list[int], queries: list[list[int]]) -> list[int]:
    # prefix[i] is the XOR of the values before position i.
    prefix = [0] * (len(arr) + 1)
    for i, value in enumerate(arr):
        up_to_here = prefix[i] ^ value
        prefix[i + 1] = up_to_here
    answers = []
    for left, right in queries:
        up_to_right = prefix[right + 1]
        before_left = prefix[left]
        answers.append(up_to_right ^ before_left)
    return answers
