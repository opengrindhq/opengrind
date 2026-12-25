function largestPerimeter(nums) {
    const sides = [...nums].sort((x, y) => x - y);
    for (let i = sides.length - 1; i >= 2; i--) {
        const longest = sides[i];
        // The two sides just below are the longest partners this one can have.
        const shortest = sides[i - 2], mid = sides[i - 1];
        const total = shortest + mid;
        if (total > longest) return total + longest;
    }
    return 0;
}
