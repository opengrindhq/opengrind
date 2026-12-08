function minFinalLength(nums) {
    const least = nums.reduce((a, b) => Math.min(a, b));
    let copies = 0;
    for (const x of nums) {
        // A value that leaves a remainder can keep shrinking the list until one value is left.
        if (x % least !== 0) return 1;
        if (x === least) copies++;
    }
    // Every value is a multiple of the least one, so only its copies matter: they pair up.
    return Math.floor((copies + 1) / 2);
}
