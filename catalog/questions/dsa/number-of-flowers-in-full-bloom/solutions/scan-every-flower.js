function fullBloomFlowers(flowers, people) {
    const answer = [];
    for (const t of people) {
        let inBloom = 0;
        for (const [start, end] of flowers) {
            if (start <= t && t <= end) inBloom++;  // both the first and the last day count
        }
        answer.push(inBloom);
    }
    return answer;
}
