function findTheWinner(n, k) {
    // The front of the queue is the friend the round starts at.
    const friends = [];
    for (let friendNumber = 1; friendNumber <= n; friendNumber++) {
        friends.push(friendNumber);
    }
    while (friends.length > 1) {
        // The first k - 1 friends counted go to the back, still in the circle.
        for (let counted = 1; counted < k; counted++) {
            friends.push(friends.shift());
        }
        // The k-th friend counted is now in front, and leaves.
        const leaver = friends.shift();
    }
    return friends[0];
}
