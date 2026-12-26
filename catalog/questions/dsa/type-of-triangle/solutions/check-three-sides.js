function triangleType(nums) {
    const [a, b, c] = nums;
    const total = a + b + c;
    for (const side of nums) {
        const others = total - side;
        // Each side must be shorter than the other two together. A flat line does not count.
        if (others <= side) return "none";
    }
    // One different length, then two, then three.
    if (a === b && b === c) return "equilateral";
    if (a === b || b === c || a === c) return "isosceles";
    return "scalene";
}
