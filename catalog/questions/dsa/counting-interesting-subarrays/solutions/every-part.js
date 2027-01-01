function countInterestingSubarrays(nums, modulo, k) {
    let answer = 0;
    for (let start = 0; start < nums.length; start++) {
        let marks = 0;  // marked positions in the part from start to end
        for (let end = start; end < nums.length; end++) {
            const mark = nums[end] % modulo === k ? 1 : 0;
            marks += mark;
            const remainder = marks % modulo;
            if (remainder === k) answer++;
        }
    }
    return answer;
}
