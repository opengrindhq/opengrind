function triangleType(nums) {
    const [a, b, c] = nums;
    // Each side must be shorter than the other two together; a flat line does not count.
    if (a + b <= c || b + c <= a || a + c <= b) return "none";
    if (a === b && b === c) return "equilateral";
    if (a === b || b === c || a === c) return "isosceles";
    return "scalene";
}
