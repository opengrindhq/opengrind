function bestRun(values) {
    let best = values[0], current = values[0];
    for (let i = 1; i < values.length; i++) {
        const v = values[i];
        current = Math.max(current + v, v);
        best = Math.max(best, current);
    }
    return best;
}

function maxSubarraySum(nums) {
    let answer = bestRun(nums);
    for (const x of new Set(nums)) {
        const rest = nums.filter((v) => v !== x);
        if (rest.length > 0) {
            const candidate = bestRun(rest);
            answer = Math.max(answer, candidate);
        }
    }
    return answer;
}
