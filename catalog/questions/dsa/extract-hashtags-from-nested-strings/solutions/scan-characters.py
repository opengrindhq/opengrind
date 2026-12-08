def extract_hashtag_strings(rows: list[list[str]]) -> list[str]:
    result = []
    for row in rows:
        for s in row:
            for i in range(len(s)):
                if s[i] == '#' and (i == 0 or s[i - 1] == ' ') and i + 1 < len(s) and s[i + 1].isalnum():
                    result.append(s)
                    break
    return result
