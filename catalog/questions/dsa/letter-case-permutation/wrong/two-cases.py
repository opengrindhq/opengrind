def letter_case_permutation(s: str) -> list[str]:
    return sorted({s.lower(), s.upper()})
