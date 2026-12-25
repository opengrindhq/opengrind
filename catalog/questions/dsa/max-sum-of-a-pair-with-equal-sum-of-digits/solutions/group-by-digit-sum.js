function maximumSum(nums) {
    const topTwo = new Map();
    let answer = -1;
    for (const x of nums) {
        let s = 0;
        for (let v = x; v > 0; v = Math.floor(v / 10)) s += v % 10;
        if (!topTwo.has(s)) topTwo.set(s, []);
        const group = topTwo.get(s);
        group.push(x);
        group.sort((a, b) => b - a);
        if (group.length > 2) group.pop(); // a better pair never needs the smallest of three
        if (group.length === 2) {
            const total = group[0] + group[1];
            answer = Math.max(answer, total);
        }
    }
    return answer;
}
