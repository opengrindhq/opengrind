function sortArrayByParity(nums) {
    const keyed = [];
    for (const num of nums) {
        const key = num % 2; // 0 for even, 1 for odd
        keyed.push([key, num]);
    }
    const byKey = [...keyed].sort((a, b) => a[0] - b[0]);
    return byKey.map((pair) => pair[1]);
}
