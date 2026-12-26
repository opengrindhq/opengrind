function passThePillow(n, time) {
    let holder = 1, direction = 1;
    for (let second = 0; second < time; second++) {
        if (holder === n) {
            direction = -1;
        } else if (holder === 1) {
            direction = 1;
        }
        holder += direction;
    }
    return holder;
}
