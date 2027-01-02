def extract_hashtag_strings(rows: list[list[str]]) -> list[str]:
    result = []
    for row in rows:
        for s in row:
            words = s.split(' ')
            for word in words:
                is_tag = len(word) > 1 and word[0] == '#' and word[1].isalnum()
                if is_tag:
                    result.append(s)
                    break
    return result
