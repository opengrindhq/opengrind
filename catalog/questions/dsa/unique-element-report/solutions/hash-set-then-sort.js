function distinctReport(nums) {
    const seen = new Set();
    for (const x of nums) {
        seen.add(x); // a repeat changes nothing
    }
    const distinct = [...seen].sort((a, b) => a - b); // as numbers, not as text
    const count = distinct.length;
    const report = [count, ...distinct];
    return report;
}
