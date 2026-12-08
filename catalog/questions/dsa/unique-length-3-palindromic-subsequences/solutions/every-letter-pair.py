def count_palindromic_subsequence(s: str) -> int:
    letters = "abcdefghijklmnopqrstuvwxyz"
    total = 0
    for end in letters:
        for middle in letters:
            target = end + middle + end
            # Read the word once, matching the target letters in order.
            matched = 0
            for letter in s:
                if letter == target[matched]:
                    matched += 1
                    if matched == 3:
                        break
            if matched == 3:
                total += 1
    return total
