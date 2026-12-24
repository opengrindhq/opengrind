function maximumCandies(candies, k) {
    let largest = 0;
    for (const c of candies) largest = Math.max(largest, c);
    // From the largest pile down: the first size that feeds k children is the largest that does.
    for (let size = largest; size > 0; size--) {
        let shares = 0;
        for (const c of candies) shares += Math.floor(c / size);
        if (shares >= k) return size;
    }
    return 0;
}
