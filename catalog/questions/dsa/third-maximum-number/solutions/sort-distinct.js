function thirdMax(nums) {
    const distinct = [...new Set(nums)].sort((a, b) => b - a);
    if (distinct.length >= 3) return distinct[2];
    return distinct[0];
}
