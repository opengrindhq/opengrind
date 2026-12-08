function xorBeauty(nums) {
    let answer = 0;
    for (const x of nums) {
        answer ^= x;
    }
    return answer;
}
