def remove_trailing_zeros(num: str) -> str:
    # Wrong on purpose: deletes every zero, not only the trailing ones.
    return num.replace("0", "")
