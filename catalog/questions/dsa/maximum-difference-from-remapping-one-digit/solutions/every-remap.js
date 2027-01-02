function minMaxDifference(num) {
    const digits = String(num);
    let largest = num, smallest = num;
    for (const old of digits) {
        for (const next of "0123456789") {
            const result = digits.split(old).join(next);  // every copy of old changes
            largest = Math.max(largest, Number(result));
            smallest = Math.min(smallest, Number(result));
        }
    }
    return largest - smallest;
}
