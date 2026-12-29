function minOperations(nums) {
    const row = nums.slice();
    let ops = 0;
    const stretches = [[0, row.length - 1]];
    for (const [first, last] of stretches) { // the list grows as stretches are split
        let low = row[first];
        for (let i = first; i <= last; i++) low = Math.min(low, row[i]);
        if (low > 0) ops++;
        let begin = first;
        for (let i = first; i <= last; i++) {
            if (row[i] === low) {
                row[i] = 0;
                if (begin < i) stretches.push([begin, i - 1]);
                begin = i + 1;
            }
        }
        if (begin <= last) stretches.push([begin, last]);
    }
    return ops;
}
