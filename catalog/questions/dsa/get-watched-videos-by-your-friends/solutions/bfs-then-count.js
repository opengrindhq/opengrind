/**
 * @param {string[][]} watchedVideos
 * @param {number[][]} friends
 * @param {number} id
 * @param {number} level
 * @return {string[]}
 */
function watchedVideosByFriends(watchedVideos, friends, id, level) {
    const steps = new Array(friends.length).fill(-1);
    steps[id] = 0;
    const queue = [id];
    for (let head = 0; head < queue.length; head++) {
        const person = queue[head];
        if (steps[person] === level) continue;
        for (const other of friends[person]) {
            if (steps[other] === -1) {
                steps[other] = steps[person] + 1;
                queue.push(other);
            }
        }
    }
    const counts = new Map();
    for (let person = 0; person < friends.length; person++) {
        if (steps[person] !== level) continue;
        for (const video of new Set(watchedVideos[person])) {
            counts.set(video, (counts.get(video) || 0) + 1);
        }
    }
    return [...counts.keys()].sort((a, b) => {
        const byCount = counts.get(a) - counts.get(b);
        if (byCount !== 0) return byCount;
        return a < b ? -1 : a > b ? 1 : 0;
    });
}
