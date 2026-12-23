def longest_common_prefix(strs: list[str]) -> str:
    prefix = strs[0]
    for row in range(1, len(strs)):
        word = strs[row]
        # Cut one letter at a time until this word starts with the candidate.
        while not word.startswith(prefix):
            prefix = prefix[:-1]
    return prefix
