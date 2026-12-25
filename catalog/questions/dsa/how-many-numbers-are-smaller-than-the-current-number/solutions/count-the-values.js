function smallerNumbersThanCurrent(nums) {
    const count = new Array(101).fill(0);
    for (const x of nums) {
        count[x]++;
    }
    // smaller[v] is how many numbers in the list are below v, for each v in the list.
    const smaller = new Array(101).fill(0);
    let total = 0;
    for (let v = 0; v < 101; v++) {
        if (count[v] > 0) {
            smaller[v] = total;
            total += count[v];
        }
    }
    const answer = [];
    for (const x of nums) {
        answer.push(smaller[x]);
    }
    return answer;
}
