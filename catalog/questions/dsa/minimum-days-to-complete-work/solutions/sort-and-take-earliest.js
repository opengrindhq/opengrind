function minDays(day1, day2) {
    const works = day1.map((d, i) => [d, day2[i]]);
    works.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    let prev = 0;
    for (const [d1, d2] of works) prev = d2 >= prev ? d2 : d1;
    return prev;
}
