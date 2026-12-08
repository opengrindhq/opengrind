function splitIntoFourParts(nums) {
    const size = Math.floor(nums.length / 4);
    return [
        nums.slice(0, size),
        nums.slice(size, 2 * size),
        nums.slice(2 * size, 3 * size),
        nums.slice(3 * size),
    ];
}
