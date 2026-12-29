function minFinalLength(nums) {
    // Largest first, so the least value is always at the end.
    const ordered = [...nums].sort((a, b) => b - a);
    const values = [...ordered];
    const stuck = [];
    while (values.length > 1) {
        const least = values.pop();
        // Look for a value the least one doesn't divide. If there is none, this picks the largest value.
        let pick = 0;
        for (let k = 1; k < values.length; k++) {
            if (values[k] % least > values[pick] % least) pick = k;
        }
        const other = values.splice(pick, 1)[0];
        // Dividing a multiple by the least value gives zero, so divide the other way round.
        const [top, bottom] = other % least !== 0 ? [other, least] : [least, other];
        const rest = top % bottom;
        if (rest !== 0) values.push(rest);
        else stuck.push(rest);
    }
    return values.length + stuck.length;
}
