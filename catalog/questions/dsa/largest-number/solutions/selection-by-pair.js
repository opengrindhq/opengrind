function largestNumber(nums) {
    const parts = nums.map(String);
    const picked = [];
    while (parts.length > 0) {
        let best = 0;
        for (let i = 1; i < parts.length; i++) {
            const a = parts[i], b = parts[best];
            const ab = a + b, ba = b + a; // same length, so the bigger text is the bigger number
            if (ab > ba) best = i;
        }
        picked.push(parts.splice(best, 1)[0]);
    }
    const joined = picked.join("");
    return joined[0] === "0" ? "0" : joined;
}
