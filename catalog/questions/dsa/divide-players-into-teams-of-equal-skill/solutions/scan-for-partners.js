function dividePlayers(skill) {
    const teams = skill.length / 2;
    const everyone = skill.reduce((sum, s) => sum + s, 0);
    if (everyone % teams !== 0) return -1;
    const target = everyone / teams;
    const left = skill.slice();
    let total = 0;
    while (left.length > 0) {
        const player = left.pop();
        const need = target - player;
        let partner = -1;
        for (let k = 0; k < left.length; k++) {
            if (left[k] === need) {
                partner = k;
                break;
            }
        }
        if (partner < 0) return -1;
        left.splice(partner, 1);
        const product = player * need;
        total += product;
    }
    return total;
}
