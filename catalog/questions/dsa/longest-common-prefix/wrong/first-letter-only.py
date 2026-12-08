def longest_common_prefix(strs: list[str]) -> str:
    # Wrong on purpose: stops after checking the first letter.
    if not strs[0]:
        return ""
    letter = strs[0][0]
    return letter if all(word[:1] == letter for word in strs) else ""
