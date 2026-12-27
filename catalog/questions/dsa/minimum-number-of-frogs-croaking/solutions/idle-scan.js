function minNumberOfFrogs(croak_of_frogs) {
    const letters = "croak";
    // progress[f] is how many letters of its current call frog f has printed; 0 means it is free.
    const progress = [];
    for (const ch of croak_of_frogs) {
        const s = letters.indexOf(ch);
        let frog = 0;
        while (frog < progress.length && progress[frog] !== s) frog++;
        if (frog === progress.length) {
            if (s !== 0) return -1;
            progress.push(0);
        }
        progress[frog] = (s + 1) % 5;
    }
    return progress.every((p) => p === 0) ? progress.length : -1;
}
