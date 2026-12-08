function findDifferentBinaryString(nums) {
    let answer = "";
    for (let i = 0; i < nums.length; i++) {
        // Bit i is the opposite of bit i of nums[i], so the answer differs from every string in nums.
        answer += nums[i][i] === "0" ? "1" : "0";
    }
    return answer;
}
