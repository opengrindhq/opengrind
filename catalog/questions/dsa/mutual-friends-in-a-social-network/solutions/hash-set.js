function commonFriends(friends, a, b) {
    const theirs = new Set(friends[b]);
    return friends[a].filter(x => theirs.has(x)).sort((x, y) => x - y);
}
