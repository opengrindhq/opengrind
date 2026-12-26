function maximumCount(nums) {
    let positives = 0;
    let negatives = 0;
    for (const value of nums) {
        if (value > 0) positives++;
        else if (value < 0) negatives++;
    }
    return Math.max(positives, negatives);
}
