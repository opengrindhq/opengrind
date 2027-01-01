def count_k_constraint_substrings(s: str, k: int, queries: list[list[int]]) -> list[int]:
    answers = []
    for left, right in queries:
        zeros = ones = 0
        end = left - 1
        total = 0
        for start in range(left, right + 1):
            while end + 1 <= right:
                nz = zeros + (s[end + 1] == "0")
                no = ones + (s[end + 1] == "1")
                if min(nz, no) > k:
                    break
                zeros, ones = nz, no
                end += 1
            count = end - start + 1
            total += count
            if s[start] == "0":
                zeros -= 1
            else:
                ones -= 1
        answers.append(total)
    return answers
