function commonFriends(friends, a, b) {
    const out = [];
    for (const x of friends[a]) {
        if (friends[b].includes(x)) out.push(x);
    }
    return out.sort((x, y) => x - y);
}
