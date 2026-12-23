class Solution {
public:
    int findTheWinner(int n, int k) {
        // The front of the queue is the friend the round starts at.
        queue<int> friends;
        for (int friendNumber = 1; friendNumber <= n; friendNumber++) {
            friends.push(friendNumber);
        }
        while (friends.size() > 1) {
            // The first k - 1 friends counted go to the back, still in the circle.
            for (int counted = 1; counted < k; counted++) {
                friends.push(friends.front());
                friends.pop();
            }
            // The k-th friend counted is now in front, and leaves.
            int leaver = friends.front();
            friends.pop();
        }
        return friends.front();
    }
};
