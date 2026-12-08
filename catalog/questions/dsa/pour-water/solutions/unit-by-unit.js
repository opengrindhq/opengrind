function pourWater(heights, volume, k) {
    const level = heights.slice();
    const n = level.length;
    for (let unit = 0; unit < volume; unit++) {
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
        let spot = k;
        if (level[left] < level[k]) spot = left;
        else if (level[right] < level[k]) spot = right;
        level[spot]++;
    }
    return level;
}
