function largestNumber(nums) {
    const parts = nums.map(String);
    parts.sort((a, b) => {
        const ab = a + b, ba = b + a;
        return ab > ba ? -1 : ab < ba ? 1 : 0;
    });
    const joined = parts.join("");
    return joined[0] === "0" ? "0" : joined;
}
