function averageIncomeByCountry(countries, incomes) {
    const totals = new Map();
    const counts = new Map();
    for (let i = 0; i < countries.length; i++) {
        totals.set(countries[i], (totals.get(countries[i]) || 0) + incomes[i]);
        counts.set(countries[i], (counts.get(countries[i]) || 0) + 1);
    }
    return [...totals.keys()].sort().map(name => `${name}=${Math.floor(totals.get(name) / counts.get(name))}`);
}
