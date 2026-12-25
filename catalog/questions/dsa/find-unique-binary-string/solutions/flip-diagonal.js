function findDifferentBinaryString(nums) {
    let answer = "";
    for (let i = 0; i < nums.length; i++) {
        const bit = nums[i][i];
        // The opposite bit makes the answer differ from nums[i] at position i.
        const opposite = bit === "0" ? "1" : "0";
        answer += opposite;
    }
    return answer;
}
