function totalMoney(n) {
    let total = 0;
    for (let day = 0; day < n; day++) {
        // How many weeks came before this day, and how many days before it in its own week.
        const week = Math.floor(day / 7);
        const place = day % 7;
        const amount = week + place + 1;
        total += amount;
    }
    return total;
}
