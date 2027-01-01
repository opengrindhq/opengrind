function countInterestingSubarrays(nums, modulo, k) {
    const seen = new Map([[0, 1]]);  // how many times each running count has come up; the empty start counts once
    let count = 0;                   // marked positions so far, kept mod modulo
    let answer = 0;
    for (const x of nums) {
        const mark = x % modulo === k ? 1 : 0;
        count = (count + mark) % modulo;
        // The count just before a part that ends here and passes. Adding modulo keeps it from going negative.
        const need = (count - k + modulo) % modulo;
        const found = seen.get(need) || 0;
        answer += found;
        seen.set(count, (seen.get(count) || 0) + 1);
    }
    return answer;
}
