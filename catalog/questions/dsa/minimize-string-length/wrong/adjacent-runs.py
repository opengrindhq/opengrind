def minimized_string_length(s: str) -> int:
    # Wrong on purpose: merges only neighbouring copies, as if the operations could reach nothing else.
    runs = 1
    for i in range(1, len(s)):
        if s[i] != s[i - 1]:
            runs += 1
    return runs
