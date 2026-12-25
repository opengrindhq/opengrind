function minimalKSum(nums, k) {
    const values = [...new Set(nums)].sort((a, b) => a - b);

    // Sum of `count` consecutive numbers starting at `first`: lowest plus highest, times how many, halved.
    // Halving the even factor first keeps every step a whole number.
    const sumFrom = (first, count) => {
        const end = first + count - 1;
        return count % 2 === 0 ? (count / 2) * (first + end) : count * ((first + end) / 2);
    };

    let total = 0;
    let need = k;
    let last = 0; // the last listed value passed so far
    for (const x of values) {
        if (need === 0) break;
        // The gap before x holds the free numbers last + 1 up to x - 1.
        const take = Math.min(x - last - 1, need);
        if (take > 0) {
            const added = sumFrom(last + 1, take);
            total += added;
            need -= take;
        }
        last = x;
    }
    // Every number after the last value passed is free.
    const added = sumFrom(last + 1, need);
    total += added;
    const answer = total;
    return answer;
}
