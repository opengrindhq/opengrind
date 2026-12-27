function addDays(year, month, day, days) {
    const monthLength = (y, m) => {
        if (m === 2) {
            const leap = y % 4 === 0 && (y % 100 !== 0 || y % 400 === 0);
            return leap ? 29 : 28;
        }
        return [4, 6, 9, 11].includes(m) ? 30 : 31;
    };

    for (let i = 0; i < days; i++) {
        day++;
        if (day > monthLength(year, month)) {
            day = 1;
            month++;
            if (month > 12) {
                month = 1;
                year++;
            }
        }
    }
    return [year, month, day];
}
