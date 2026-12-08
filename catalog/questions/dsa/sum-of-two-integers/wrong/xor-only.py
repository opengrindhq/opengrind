def get_sum(a: int, b: int) -> int:
    # Wrong on purpose: adds each bit on its own and drops every carry.
    return a ^ b
