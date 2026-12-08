def letter_case_permutation(s: str) -> list[str]:
    results = [""]
    for ch in s:
        if ch.isalpha():
            results = [r + c for r in results for c in (ch.lower(), ch.upper())]
        else:
            results = [r + ch for r in results]
    return results
