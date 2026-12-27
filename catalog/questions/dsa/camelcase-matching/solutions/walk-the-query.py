def camel_match(queries: list[str], pattern: str) -> list[bool]:
    answer = []
    for query in queries:
        # j: how many pattern letters are found, so pattern[j] is the letter needed next.
        j = 0
        ok = True
        for ch in query:
            if j < len(pattern) and ch == pattern[j]:
                j += 1
            elif ch.isupper():
                # A capital letter the pattern cannot supply at this point rules the query out.
                ok = False
                break
        answer.append(ok and j == len(pattern))
    return answer
