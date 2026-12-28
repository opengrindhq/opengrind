function allUniqueInRanges(nums, queries) {
    const answers = [];
    for (const [l, r] of queries) {
        const length = r - l + 1;
        const seen = new Set(nums.slice(l, r + 1)); // a set keeps each value once
        answers.push(seen.size === length);
    }
    return answers;
}
