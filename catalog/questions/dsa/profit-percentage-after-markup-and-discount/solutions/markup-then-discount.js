function profitPercent(cost) {
    const marked = cost * 120 / 100;
    const sold = marked * 90 / 100;
    return (sold - cost) / cost * 100;
}
