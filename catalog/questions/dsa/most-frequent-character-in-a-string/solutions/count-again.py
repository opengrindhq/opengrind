def most_frequent_char(s: str) -> str:
    best = s[0]
    best_count = 0
    for i in range(len(s)):
        letter = s[i]
        count = 0
        for j in range(len(s)):
            if s[j] == letter:
                count += 1
        if count > best_count:  # a tie keeps the earlier character
            best = letter
            best_count = count
    return best
