function maximumSum(nums) {
    const ordered = [...nums].sort((a, b) => b - a);
    const firstOfSum = new Map();
    let answer = -1;
    for (const x of ordered) {
        let s = 0;
        for (let v = x; v > 0; v = Math.floor(v / 10)) s += v % 10;
        if (firstOfSum.has(s)) {
            const largest = firstOfSum.get(s); // the first number seen with this sum is its largest
            const total = largest + x;
            answer = Math.max(answer, total);
        } else {
            firstOfSum.set(s, x);
        }
    }
    return answer;
}
