function countLongestIncreasing(nums) {
    const n = nums.length;
    const length = new Array(n).fill(1); // the longest rising run that ends at each position
    const ways = new Array(n).fill(1); // how many runs of that length end there
    for (let i = 0; i < n; i++) {
        let before = []; // positions that can come just before i in a longest run ending at i
        for (let j = 0; j < i; j++) {
            if (nums[j] < nums[i]) {
                if (length[j] + 1 > length[i]) {
                    length[i] = length[j] + 1;
                    before = [j];
                } else if (length[j] + 1 === length[i]) {
                    before.push(j);
                }
            }
        }
        if (before.length > 0) {
            ways[i] = before.reduce((sum, j) => sum + ways[j], 0);
        }
    }
    const best = Math.max(...length);
    let total = 0;
    for (let i = 0; i < n; i++) {
        if (length[i] === best) total += ways[i];
    }
    return total;
}
