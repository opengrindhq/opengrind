function sortedSquares(nums) {
    const squares = [];
    for (const num of nums) {
        const square = num * num;
        squares.push(square);
    }
    const result = [...squares].sort((a, b) => a - b);
    return result;
}
