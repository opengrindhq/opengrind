function lastStoneWeight(stones) {
    let pile = [...stones];
    while (pile.length > 1) {
        const ordered = [...pile].sort((a, b) => b - a); // the whole pile again, heaviest first
        const heavier = ordered[0];
        const lighter = ordered[1];
        const leftover = heavier - lighter;
        pile = ordered.slice(2);
        if (leftover > 0) pile.push(leftover);
    }
    return pile.length > 0 ? pile[0] : 0;
}
