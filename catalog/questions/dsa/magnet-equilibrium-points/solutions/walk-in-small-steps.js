const STEPS_PER_UNIT = 1000; // one step is 0.001

function magnetEquilibria(positions) {
    const n = positions.length;
    const result = [];
    for (let i = 0; i + 1 < n; i++) {
        let x = positions[i + 1];
        for (let step = 1; step < (positions[i + 1] - positions[i]) * STEPS_PER_UNIT; step++) {
            x = positions[i] + step / STEPS_PER_UNIT;
            let left = 0, right = 0;
            for (let j = 0; j <= i; j++) left += 1 / (x - positions[j]);
            for (let j = i + 1; j < n; j++) right += 1 / (positions[j] - x);
            if (left <= right) break;
        }
        // The sides changed over during the last step, so take the middle of it.
        result.push(x - 0.5 / STEPS_PER_UNIT);
    }
    return result;
}
