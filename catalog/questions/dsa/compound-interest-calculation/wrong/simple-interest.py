def final_amount(principal: float, rate: float, periods: int) -> float:
    # Wrong on purpose: simple interest, worked out on the principal only.
    return principal * (1 + rate / 100 * periods)
