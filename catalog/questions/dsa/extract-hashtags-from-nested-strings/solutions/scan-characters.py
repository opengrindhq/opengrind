def extract_hashtag_strings(rows: list[list[str]]) -> list[str]:
    result = []
    for row in rows:
        for s in row:
            for i in range(len(s)):
                if s[i] != '#':
                    continue
                # Past either end of the string counts as a space.
                before = s[i - 1] if i > 0 else ' '
                after = s[i + 1] if i + 1 < len(s) else ' '
                is_tag = before == ' ' and after.isalnum()
                if is_tag:
                    result.append(s)
                    break
    return result
