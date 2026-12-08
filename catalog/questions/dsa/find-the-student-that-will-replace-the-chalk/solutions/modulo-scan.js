function chalkReplacer(chalk, k) {
    const total = chalk.reduce((sum, use) => sum + use, 0);
    let left = k % total;
    for (let i = 0; i < chalk.length; i++) {
        if (left < chalk[i]) return i;
        left -= chalk[i];
    }
    return -1;
}
