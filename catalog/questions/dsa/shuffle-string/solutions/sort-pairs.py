def restore_string(s: str, indices: list[int]) -> str:
    return "".join(ch for _, ch in sorted(zip(indices, s)))
