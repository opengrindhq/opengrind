function isPossible(nums) {
    const runs = [];  // each open run as [last value, length]
    for (const x of nums) {
        const need = x - 1;
        const takers = [];
        for (let i = 0; i < runs.length; i++) {
            if (runs[i][0] === need) takers.push(i);
        }
        if (takers.length > 0) {
            let pick = takers[0];
            for (const i of takers) {
                if (runs[i][1] < runs[pick][1]) pick = i;  // the shortest run that can take x
            }
            runs[pick][0] = x;
            runs[pick][1]++;
        } else {
            runs.push([x, 1]);
        }
    }
    return runs.every((run) => run[1] >= 3);
}
