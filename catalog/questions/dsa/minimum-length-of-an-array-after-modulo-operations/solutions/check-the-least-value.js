function minFinalLength(nums) {
    const least = nums.reduce((a, b) => Math.min(a, b));
    let copies = 0;
    for (const x of nums) {
        const left = x % least;
        // A remainder is less than every value here, so it can clear the whole list by itself.
        if (left !== 0) return 1;
        if (x === least) copies++;
    }
    // Every value is a multiple of the least one, so only its copies matter: they pair up.
    return Math.floor((copies + 1) / 2);
}
