function journeyEnergy(energy, wind, startEnergy) {
    let e = startEnergy;
    for (let i = 0; i + 1 < energy.length; i++) {
        const cost = wind[i] > 0 ? 0 : (wind[i] < 0 ? 1 - wind[i] : 1);
        if (e < cost) return -1;
        e = e - cost + energy[i + 1];
    }
    return e;
}
