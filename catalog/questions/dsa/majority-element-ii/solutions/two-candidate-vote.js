function majorityElement(nums) {
    const n = nums.length;
    let first = null, second = null;
    let firstVotes = 0, secondVotes = 0;
    for (const value of nums) {
        // Look for a match before filling an empty place, so no value takes both.
        if (value === first) {
            firstVotes++;
        } else if (value === second) {
            secondVotes++;
        } else if (firstVotes === 0) {
            first = value; firstVotes = 1;
        } else if (secondVotes === 0) {
            second = value; secondVotes = 1;
        } else {
            // Three different values leave together: this one and a copy of each candidate.
            firstVotes--;
            secondVotes--;
        }
    }
    const result = [];
    for (const candidate of [first, second]) {
        if (candidate === null) continue;
        let count = 0;
        for (const value of nums) if (value === candidate) count++;
        const tripled = 3 * count;
        if (tripled > n) result.push(candidate);
    }
    return result;
}
