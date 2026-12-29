function minTimeToPublishComics(comics, printing, binders, minutes) {
    const printerFree = new Array(printing.length).fill(0); // the minute each printer is free again
    const binderFree = new Array(binders).fill(0); // the minute each binder is free again
    let done = 0;
    for (let j = 0; j < comics; j++) {
        // The printer that would finish this comic first. On a tie, either will do.
        let printer = 0;
        for (let i = 0; i < printing.length; i++) {
            if (printerFree[i] + printing[i] <= printerFree[printer] + printing[printer]) printer = i;
        }
        const began = printerFree[printer];
        const ready = began + printing[printer];
        printerFree[printer] = ready;
        // The binder that is free first.
        let binder = 0;
        for (let b = 0; b < binders; b++) {
            if (binderFree[b] < binderFree[binder]) binder = b;
        }
        const freeAt = binderFree[binder];
        const start = Math.max(ready, freeAt);
        done = start + minutes;
        binderFree[binder] = done;
    }
    return done;
}
