function majorityElement(nums) {
    let first = null, second = null;
    let firstVotes = 0, secondVotes = 0;
    for (const v of nums) {
        if (v === first) {
            firstVotes++;
        } else if (v === second) {
            secondVotes++;
        } else if (firstVotes === 0) {
            first = v; firstVotes = 1;
        } else if (secondVotes === 0) {
            second = v; secondVotes = 1;
        } else {
            firstVotes--;
            secondVotes--;
        }
    }
    const n = nums.length;
    const result = [];
    for (const c of [first, second]) {
        if (c === null) continue;
        const count = nums.filter((v) => v === c).length;
        if (3 * count > n) result.push(c);
    }
    return result;
}
