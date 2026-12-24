function numRescueBoats(people, limit) {
    const left = [...people].sort((a, b) => b - a);
    let boats = 0;
    while (left.length > 0) {
        const heaviest = left.shift();
        let partner = -1;
        for (let k = 0; k < left.length; k++) {
            const together = heaviest + left[k];
            if (together <= limit) {
                partner = k;
                break;
            }
        }
        if (partner >= 0) left.splice(partner, 1);
        boats++;
    }
    return boats;
}
