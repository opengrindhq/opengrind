function alertNames(keyName, keyTime) {
    const minutes = keyTime.map((clock) => Number(clock.slice(0, 2)) * 60 + Number(clock.slice(3)));
    const alerted = new Set();
    for (let i = 0; i < keyName.length; i++) {
        const inside = [];
        for (let j = 0; j < keyName.length; j++) {
            const later = minutes[j] - minutes[i];
            if (keyName[j] === keyName[i] && later >= 0 && later <= 60) inside.push(j);
        }
        if (inside.length >= 3) alerted.add(keyName[i]);
    }
    return [...alerted].sort();
}
