function totalSalary(basic, grade) {
    const allowance = grade === 'A' ? 1700 : grade === 'B' ? 1500 : 1300;
    return Math.floor((159 * basic + 100 * allowance + 50) / 100);
}
