function minimalKSum(nums, k) {
    const values = [...new Set(nums)].sort((a, b) => a - b);

    // Sum of `count` consecutive whole numbers starting at `first`. The product is the sum itself,
    // so it stays exact even though the intermediate values are large.
    const run = (first, count) => {
        const last = first + count - 1;
        return count % 2 === 0 ? (count / 2) * (first + last) : count * ((first + last) / 2);
    };

    let total = 0;
    let last = 0;
    let need = k;
    for (const x of values) {
        if (need === 0) break;
        // Free numbers between last and x: last + 1 up to x - 1.
        const take = Math.min(x - last - 1, need);
        if (take > 0) {
            total += run(last + 1, take);
            need -= take;
        }
        last = x;
    }
    // Whatever is still needed comes right after the largest value.
    total += run(last + 1, need);
    return total;
}
