function menuBillingTotal(codes, names, prices, order) {
    const priceOf = new Map();
    for (let i = 0; i < codes.length; i++) priceOf.set(codes[i], prices[i]);
    let total = 0;
    for (const code of order) total += priceOf.get(code);
    if (total < 300) total += 50;
    return total;
}
