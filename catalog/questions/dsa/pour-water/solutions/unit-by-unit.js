function pourWater(heights, volume, k) {
    const level = heights.slice();
    const n = level.length;
    for (let unit = 1; unit <= volume; unit++) {
        const here = level[k];
        let left = k, i = k;
        while (i > 0 && level[i - 1] <= level[i]) {
            i--;
            if (level[i] < level[left]) left = i;
        }
        let right = k, j = k;
        while (j < n - 1 && level[j + 1] <= level[j]) {
            j++;
            if (level[j] < level[right]) right = j;
        }
        const leftLow = level[left], rightLow = level[right];
        let spot = k;
        if (leftLow < here) spot = left;
        else if (rightLow < here) spot = right;
        level[spot]++;
    }
    return level;
}
