def find_issuer(digits: str) -> str:
    # Wrong on purpose: the Quill range stops before 305.
    if digits.startswith("4"):
        return "Lynx"
    if len(digits) >= 2:
        two = int(digits[:2])
        if two == 34 or two == 37:
            return "Orca"
        if 51 <= two <= 55:
            return "Heron"
    if len(digits) >= 3 and 300 <= int(digits[:3]) < 305:
        return "Quill"
    if len(digits) >= 4 and 6000 <= int(digits[:4]) <= 6099:
        return "Fenwick"
    return "Unknown"
