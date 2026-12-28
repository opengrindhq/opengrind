function goesBefore(a, b) {
    if (a % 2 !== b % 2) return a % 2 === 1; // an odd value goes before an even one
    return a % 2 === 1 ? a > b : a < b;
}

function sortOddEven(nums) {
    for (let place = 0; place < nums.length; place++) {
        let best = place;
        for (let j = place + 1; j < nums.length; j++) {
            if (goesBefore(nums[j], nums[best])) best = j;
        }
        [nums[place], nums[best]] = [nums[best], nums[place]];
    }
}
