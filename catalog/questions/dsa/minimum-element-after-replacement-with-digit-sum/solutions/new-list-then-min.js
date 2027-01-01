function minElement(nums) {
    const newNums = [];
    for (const x of nums) {
        const digits = String(x);
        let total = 0;
        for (const ch of digits) {
            total += Number(ch);
        }
        newNums.push(total);
    }
    return Math.min(...newNums);
}
