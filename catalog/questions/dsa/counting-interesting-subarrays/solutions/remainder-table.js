function countInterestingSubarrays(nums, modulo, k) {
    const seen = new Map();  // how many earlier running counts had each remainder
    seen.set(0, 1);          // the empty start, before the first position
    let count = 0;           // running count of marked positions, kept mod modulo
    let answer = 0;
    for (const x of nums) {
        if (x % modulo === k) count = (count + 1) % modulo;
        const need = ((count - k) % modulo + modulo) % modulo;
        answer += seen.get(need) || 0;
        seen.set(count, (seen.get(count) || 0) + 1);
    }
    return answer;
}
