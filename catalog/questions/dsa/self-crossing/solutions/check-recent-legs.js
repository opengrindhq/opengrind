function isSelfCrossing(distance) {
    for (let i = 3; i < distance.length; i++) {
        const leg = distance[i];
        const oneBack = distance[i - 1];
        const twoBack = distance[i - 2];
        const threeBack = distance[i - 3];
        const fourBack = i >= 4 ? distance[i - 4] : 0;
        const fiveBack = i >= 5 ? distance[i - 5] : 0;
        // How far ahead the near end of the leg four back is, and the whole leg five back.
        const gap = twoBack - fourBack;

        // The new leg cuts across the leg three back.
        if (oneBack <= threeBack && leg >= twoBack) return true;
        // The new leg runs into the end of the leg four back, on the same line.
        if (i >= 4 && oneBack === threeBack && leg >= gap) return true;
        // The new leg meets the leg five back from outside.
        if (i >= 5 && gap >= 0 && oneBack <= threeBack && oneBack + fiveBack >= threeBack && leg >= gap) return true;
    }
    return false;
}
