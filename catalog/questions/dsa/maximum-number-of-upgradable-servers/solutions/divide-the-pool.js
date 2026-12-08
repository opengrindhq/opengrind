function maxUpgrades(count, upgrade, sell, money) {
    return count.map((c, i) => Math.min(c, Math.floor((money[i] + c * sell[i]) / (upgrade[i] + sell[i]))));
}
