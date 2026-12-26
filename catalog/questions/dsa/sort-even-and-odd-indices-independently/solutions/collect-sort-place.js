function collect(nums, evenGroup, oddGroup) {
    for (let i = 0; i < nums.length; i++) {
        if (i % 2 === 0) {
            evenGroup.push(nums[i]);
        } else {
            oddGroup.push(nums[i]);
        }
    }
}

function sortEvenOdd(nums) {
    const evens = [], odds = [];
    collect(nums, evens, odds);
    const result = new Array(nums.length).fill(0);

    // Each group is sorted on its own, so the two never mix.
    evens.sort((a, b) => a - b);
    odds.sort((a, b) => b - a);

    for (let i = 0; i < nums.length; i++) {
        const k = Math.floor(i / 2); // how many positions of the same group come before i
        result[i] = i % 2 === 0 ? evens[k] : odds[k];
    }
    return result;
}
