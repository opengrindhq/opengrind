function visibleMountains(peaks) {
    let visible = 0;
    for (let i = 0; i < peaks.length; i++) {
        const [x, y] = peaks[i];
        let cover = -1;  // the position of the first mountain found that hides this one
        for (let j = 0; j < peaks.length; j++) {
            const [px, py] = peaks[j];
            const slope = py - Math.abs(x - px);  // how high mountain j is right at x
            if (j !== i && y <= slope) {
                cover = j;
                break;
            }
        }
        if (cover === -1) visible++;
    }
    return visible;
}
