function longestSubsequence(nums, k) {
    // best[value][j]: the longest subsequence so far that ends with this value and uses at most j switches.
    const best = new Map();
    // top[j] = [length1, value1, length2, value2]: the two best entries under two different values.
    const top = [];
    for (let j = 0; j <= k; j++) top.push([0, null, 0, null]);
    let answer = 0;
    for (const x of nums) {
        if (!best.has(x)) best.set(x, new Array(k + 1).fill(0));
        const row = best.get(x);
        const extended = new Array(k + 1);
        for (let j = 0; j <= k; j++) {
            let length = row[j] + 1;
            if (j > 0) {
                const entry = top[j - 1];
                const other = entry[1] === x ? entry[2] : entry[0];
                length = Math.max(length, other + 1);
            }
            extended[j] = length;
        }
        for (let j = 0; j <= k; j++) {
            if (extended[j] > row[j]) {
                row[j] = extended[j];
                insertTop(top[j], extended[j], x);
            }
        }
        answer = Math.max(answer, extended[k]);
    }
    return answer;
}

function insertTop(entry, length, value) {
    if (entry[1] === value) {
        entry[0] = length;
    } else if (entry[3] === value) {
        if (length > entry[0]) {
            entry[2] = entry[0];
            entry[3] = entry[1];
            entry[0] = length;
            entry[1] = value;
        } else {
            entry[2] = length;
            entry[3] = value;
        }
    } else if (length > entry[0]) {
        entry[2] = entry[0];
        entry[3] = entry[1];
        entry[0] = length;
        entry[1] = value;
    } else if (length > entry[2]) {
        entry[2] = length;
        entry[3] = value;
    }
}
