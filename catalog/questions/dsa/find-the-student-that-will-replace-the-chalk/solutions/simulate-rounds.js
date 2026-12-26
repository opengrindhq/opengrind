function chalkReplacer(chalk, k) {
    // Walk the class one student at a time, starting over after every full trip.
    while (true) {
        for (let i = 0; i < chalk.length; i++) {
            const use = chalk[i];
            if (k < use) return i;
            k -= use;
        }
    }
}
