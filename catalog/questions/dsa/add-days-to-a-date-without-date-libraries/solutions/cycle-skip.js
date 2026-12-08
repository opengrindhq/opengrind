function addDays(year, month, day, days) {
    const isLeap = (y) => y % 4 === 0 && (y % 100 !== 0 || y % 400 === 0);
    const yearLength = (y) => (isLeap(y) ? 366 : 365);
    const monthLength = (y, m) => {
        if (m === 2) return isLeap(y) ? 29 : 28;
        return [4, 6, 9, 11].includes(m) ? 30 : 31;
    };

    const cycles = Math.floor(days / 146097);
    year += 400 * cycles;
    days -= 146097 * cycles;

    let pos = day + days;
    for (let m = 1; m < month; m++) pos += monthLength(year, m);

    while (pos > yearLength(year)) {
        pos -= yearLength(year);
        year++;
    }

    let mon = 1;
    while (pos > monthLength(year, mon)) {
        pos -= monthLength(year, mon);
        mon++;
    }
    return [year, mon, pos];
}
