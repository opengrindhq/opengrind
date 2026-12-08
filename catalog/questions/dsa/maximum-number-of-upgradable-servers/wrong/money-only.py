def max_upgrades(count, upgrade, sell, money):
    # Wrong on purpose: ignores the money from selling servers.
    return [min(c, m // u) for c, u, s, m in zip(count, upgrade, sell, money)]
